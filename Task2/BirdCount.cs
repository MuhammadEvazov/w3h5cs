using System;

namespace Task2;

public class BirdCount
{
    public int[] LastWeek()
    {
        return new int[] { 0, 2, 5, 3, 7, 8, 4 };
    }

    public int Today(int[] cnt)
    {
        return cnt[cnt.Length - 1];
    }

    public int[] IncrementTodaysCount(int[] cnt)
    {
        cnt[cnt.Length - 1]++;
        return cnt;
    }

    public bool HasDayWithoutBirds(int[] cnt)
    {
        foreach (int count in cnt)
        {
            if (count == 0)
                return true;
        }

        return false;
    }


    public int CountForFirstDays(int[] cnt, int numberOfDays)
    {
        int sum = 0;

        for (int i = 0; i < numberOfDays; i++)
        {
            sum += cnt[i];
        }

        return sum;
    }

    public static int BusyDays(int[] cnt)
    {
        int busyDays = 0;

        foreach (int count in cnt)
        {
            if (count >= 5)
                busyDays++;
        }

        return busyDays;
    }
}


