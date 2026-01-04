using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Handler : MonoBehaviour
{

    //KEY
    //0 - intestines / $15 / 3lbs
    //1 - liver / $25 / 2lbs
    //2 - lungs / $40 / 2lbs
    //3 - heart / $60 / 1lb
    //4 - brain / $100 / 3lb

    //0 is intestines
    //4 is brain
    public List<int> inventory;
    public List<int> betItems;
    public List<TextMeshProUGUI> texts;
    public List<RollWheel> wheels;
    public TextMeshProUGUI betPrice;
    public TextMeshProUGUI weight;
    public SpawnOrgans spawnOrgans;
    public GameObject quota;
    public AudioSource music;
    public TextMeshProUGUI quotaText;
    public GameObject loseScreen;
    int quotanum = 1;
    float quotaWeight;
    float quotaBalance;
    public bool rolling = false;
    public float current_winnings = 0;
    public bool killAllBets;
    float rolltime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        quotaBalance = 300;
        quotaWeight = 12;
        quotaText.text = "Quota " + quotanum.ToString() + ": $" + quotaBalance.ToString() + " " + quotaWeight.ToString() + "lbs";
    }

    // Update is called once per frame
    void Update()
    {
        if (rolltime <= 0f) rolling = false;
        if (rolling) rolltime -= Time.deltaTime;
        for (int i = 0; i < texts.Count; i++)
        {
            texts[i].text = inventory[i].ToString();
        }
        int totalBet = 0;
        for (int i = 0; i < betItems.Count; i++)
        {
            int itemCount = betItems[i];
            int itemValue = 0;
            switch (i)
            {
                case 0:
                    itemValue = 15;
                    break;
                case 1:
                    itemValue = 25;
                    break;
                case 2:
                    itemValue = 40;
                    break;
                case 3:
                    itemValue = 60;
                    break;
                case 4:
                    itemValue = 100;
                    break;
            }
            totalBet += itemCount * itemValue;
        }
        betPrice.text = "BET AMOUNT: $" + totalBet.ToString();
        updateWorth(totalBet);
    }

    IEnumerator Lose()
    {
        loseScreen.SetActive(true);
        music.Stop();
        foreach (TextMeshProUGUI text in FindObjectsByType<TextMeshProUGUI>(FindObjectsSortMode.None))
        {
            text.enabled = false;
        }
        
        yield return new WaitForSeconds(3.6f);
        SceneManager.LoadScene("SampleScene");
    }

    IEnumerator metQuota()
    {
        quota.transform.GetChild(0).GetComponent<AudioSource>().Play();
        while (quota.GetComponent<SpriteRenderer>().color.a < 0.99f)
        {
            quota.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, Mathf.Lerp(quota.GetComponent<SpriteRenderer>().color.a, 1, .01f));
            yield return null;
        }

        yield return new WaitForSeconds(3);

        while (quota.GetComponent<SpriteRenderer>().color.a > 0.01f)
        {
            quota.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, Mathf.Lerp(quota.GetComponent<SpriteRenderer>().color.a, 0, .01f));
            yield return null;
        }
    }

    //updates current winnings and starts the roll
    public void Roll()
    {
        current_winnings = 0;
        if (rolling) return;
        rolling = true;
        rolltime = 4.5f;
        transform.GetChild(0).GetComponent<AudioSource>().Play();
        int totalBet = 0;
        for (int i = 0; i < betItems.Count; i++)
        {
            int itemCount = betItems[i];
            int itemValue = 0;
            switch (i)
            {
                case 0:
                    itemValue = 15;
                    break;
                case 1:
                    itemValue = 25;
                    break;
                case 2:
                    itemValue = 40;
                    break;
                case 3:
                    itemValue = 60;
                    break;
                case 4:
                    itemValue = 100;
                    break;
            }
            totalBet += itemCount * itemValue;
        }
        //in results, value 0 at an index means it rolled intestines, value 4 at an index is brain
        List<int> results = new List<int>();
        foreach (RollWheel wheel in wheels)
        {
            results.Add(wheel.Roll());
        }

        if (results[0] == results[1] && results[1] == results[2])
        {
            current_winnings = Mathf.Pow(2, results[0] + 2) * totalBet;
        }
        if (results[0] == results[1] && results[1] != results[2])
        {
            current_winnings = (results[0] + 0) * totalBet;
        }
        if (results[0] != results[1] && results[1] == results[2])
        {
            current_winnings = (results[1] + 0) * totalBet;
        }
        if (results[0] == results[2] && results[0] != results[1])
        {
            current_winnings = (results[0] + 0) * totalBet;
        }
        int[] organsToSpawn = PayOutInOrgans(current_winnings);
        StartCoroutine(spawnDelay(organsToSpawn));
    }

    IEnumerator spawnDelay(int[] organsToSpawn)
    {
        yield return new WaitForSeconds(4);
        if (current_winnings == 0) killAllBets = true;
        spawnOrgans.Spawn(organsToSpawn[0], organsToSpawn[1], organsToSpawn[2], organsToSpawn[3], organsToSpawn[4]);
        yield return new WaitForSeconds(Time.deltaTime * 2);
        killAllBets = false;
    }

    int[] organValues = new int[] { 15, 25, 40, 60, 100 };

    //returns array telling how many of each organ to payout
    public int[] PayOutInOrgans(float winnings)
    {
        int[] payout = new int[5];   // 0=intestines ... 4=brain
        int minValue = organValues[0];

        while (winnings >= minValue)
        {
            float choice = UnityEngine.Random.Range(0f, 1f);
            int rolled = 0;
            for (int i = 0; i < wheels[0].chances.Count; i++)
            {
                if (wheels[0].chances[i] / 100f > choice)
                {
                    rolled = i;
                }
            }
            int value = organValues[rolled];

            if (winnings >= value)
            {
                payout[rolled] += 1;
                winnings -= value;
            }
        }

        return payout;
    }

    public void updateWorth(int totalBet)
    {
        float totalWorth = 0f;
        for (int i = 0; i < inventory.Count; i++)
        {
            int itemCount = inventory[i];
            int itemValue = 0;
            switch (i)
            {
                case 0:
                    itemValue = 15;
                    break;
                case 1:
                    itemValue = 25;
                    break;
                case 2:
                    itemValue = 40;
                    break;
                case 3:
                    itemValue = 60;
                    break;
                case 4:
                    itemValue = 100;
                    break;
            }
            totalWorth += itemCount * itemValue;
        }
        float totalWeight = 0f;
        for (int i = 0; i < inventory.Count; i++)
        {
            int itemCount = inventory[i];
            int itemValue = 0;
            switch (i)
            {
                case 0:
                    itemValue = 3;
                    break;
                case 1:
                    itemValue = 2;
                    break;
                case 2:
                    itemValue = 2;
                    break;
                case 3:
                    itemValue = 1;
                    break;
                case 4:
                    itemValue = 3;
                    break;
            }
            totalWeight += itemCount * itemValue;
        }
        if (totalBet == 0 && totalWorth == 0)
        {
            StartCoroutine(Lose());
        }
        for (int i = 0; i < betItems.Count; i++)
        {
            if (betItems[i] < 0) betItems[i] = 0;
        }
        wheels[2].baltext.text = "YOUR WORTH: $" + totalWorth.ToString();
        weight.text = "YOUR Weight: " + totalWeight.ToString() + "lbs";

        if (totalWeight >= quotaWeight && totalWorth >= quotaBalance)
        {
            StartCoroutine(metQuota());
            quotaWeight *= 2;
            quotaBalance *= 2;
            quotanum++;
            quotaText.text = "Quota " + quotanum.ToString() + ": $" + quotaBalance.ToString() + " " + quotaWeight.ToString() + "lbs";
        }
    }
}
