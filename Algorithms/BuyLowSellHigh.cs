public class BuyLowSellHigh
{
    public static void Main()
    {
        List<int[]> inputs = [
            [7, 1, 5, 3, 6, 4],
            [7, 6, 4, 3, 1],
            [1, 2, 3, 4, 5],
            [5, 1, 4, 0, 3],
            [5],
            [2, 10, 1],
        ];
        List<int> solutions = [5,0,4,3,0,8];

        for (int i = 0; i < inputs.Count; i++)
        {
            var answer = MaxProfit(inputs[i]);
            if (answer != solutions[i])
            {
                Console.WriteLine(i + ". " + false + ": " + answer + " " + solutions[i]);
                continue;
            }
            Console.WriteLine(i + ". " + true);
        }
    }

    public static int MaxProfit(int[] prices)
    {
        if(prices.Length < 2)
            return 0;

        int maxProfit = 0;
        int minPrice = prices[0];

        for(int i = 1; i < prices.Length; i++)
        {
            int profit = prices[i] - minPrice;
            if (profit > maxProfit)
            {
                maxProfit = profit;
            }
            else if (prices[i] < minPrice)
            {
                minPrice = prices[i];
            }
        }

        return maxProfit;
    }
}
