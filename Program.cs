using System;

class b2task
{
    static void Main()
    {
        int N;

        do
        {
            N = int.Parse(Console.ReadLine());
        } while (N < 1 || N > 100);

        int[] fishCounts = new int[N];
        int[] unluckyFishingDays = new int[N];
        int fishCaught;
        int count = 0;


        for (int i = 0; i < N; i++)
        {
            do
            {
                fishCaught = int.Parse(s: Console.ReadLine());
            } while (fishCaught < 0 || fishCaught > 30);

            fishCounts[i] = fishCaught;
        }

        for(int i = 0, j = 0; i < N && j < N; i++)
        {
            if (fishCounts[i] < 5)
            {
                unluckyFishingDays[j] = i + 1;
                j++;
                count++;
            }
        }

        Console.Write(count + " ");

        for (int i = 0; i < count; i++)
        {
            Console.Write(unluckyFishingDays[i] + " ");
        }
    }
}