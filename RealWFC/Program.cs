namespace RealWFC
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int size = 9;
            int value = 0;
            int averageFailed;
            int failedAttemps = 0;
            int failed = 0;
            int iterations = 10000;

            DateTime start = DateTime.Now;
            DateTime end = DateTime.Now;
            TimeSpan seconds = TimeSpan.Zero;
            TimeSpan averageSeconds = TimeSpan.Zero;

            (int, int) position = (0, 0);
            int[,] mapOG = new int[size, size];

            bool hit;
            bool set = false;

            Maps maps = new Maps();
            Components comp = new Components();
            Dictionary<(int row, int col), List<int>> _entropy = new Dictionary<(int row, int col), List<int>>();

            Run();

            Console.WriteLine("Press any key to continue...");
            Console.ReadLine();


            void Run()
            {
                for (int i = 0; i < iterations; i++)
                {
                    start = DateTime.Now;
                    mapOG = maps.map;

                    Print(ref mapOG);

                    comp.SetUp();
                    Setup(ref mapOG);

                    //Console.WriteLine("Thinking...Map 1");
                    Pass(position, mapOG, _entropy, ref failed);
                    Print(ref mapOG);

                    Reset();
                    mapOG = maps.map1;
                    Setup(ref mapOG);

                    //Console.WriteLine("Thinking...Map 2");
                    Pass(position, mapOG, _entropy, ref failed);
                    Print(ref mapOG);

                    Reset();
                    mapOG = maps.map2;
                    Setup(ref mapOG);

                    //Console.WriteLine("Thinking...Map 3");
                    Pass(position, mapOG, _entropy, ref failed);
                    Print(ref mapOG);

                    end = DateTime.Now;
                    seconds += end - start;
                    failedAttemps += failed;
                    failed = 0;
                }

                averageSeconds = seconds.Divide(iterations);
                averageFailed = failedAttemps / iterations;

                Console.WriteLine("Iterations: " + iterations);
                Console.WriteLine("Average seconds: " + averageSeconds + ", Average failed attemps: " + averageFailed);
            }

            bool Pass((int, int) pos, int[,] map, Dictionary<(int, int), List<int>> entropy, ref int failedRun)
            {
                while (true)
                {
                    GetEntropy(ref map, ref entropy);
                    pos = Next(pos, ref map, ref entropy);

                    if (pos == (-1, -1)) //successful path
                        return true;
                    else if (pos == (-2, -2))// failed path
                    {
                        failedRun++;
                        return false;
                    }

                    if (entropy[pos].Count == 1)
                    {
                        map[pos.Item1, pos.Item2] = entropy[pos][0];
                        entropy.Remove(pos);

                        if (entropy.Count == 0)
                            return true;
                    }
                    else
                    {
                        foreach (var v in entropy[pos])
                        {
                            int[,] new_map = (int[,])map.Clone();
                            Dictionary<(int, int), List<int>> new_entropy = new Dictionary<(int, int), List<int>>();

                            foreach (var kv in entropy)
                            {
                                new_entropy.Add(kv.Key, new List<int>(kv.Value));
                            }

                            new_map[pos.Item1, pos.Item2] = v;

                            if (Pass(pos, new_map, new_entropy, ref failedRun))
                            {
                                if (!set)
                                {
                                    set = true;
                                    mapOG = new_map;
                                }

                                return true;
                            }
                        }
                    }
                }
            }

            (int, int) Next((int, int) pos, ref int[,] map, ref Dictionary<(int, int), List<int>> entropy)
            {
                if (entropy.Count == 0)
                    return (-1, -1);

                (int, int) next_tile = (Int32.MaxValue, Int32.MaxValue);
                (int, int) current_best = entropy.First().Key;

                foreach (var v in entropy)
                {
                    next_tile = v.Key;

                    if (v.Value.Count < entropy[current_best].Count)
                    {
                        current_best = next_tile;
                        if (entropy[current_best].Count == 0)
                            return (-2, -2);
                    }
                }

                return current_best;
            }

            void Print(ref int[,] map)
            {
                for (int i = 0; i < map.GetLength(0); i++)
                {
                    for (int j = 0; j < map.GetLength(1); j++)
                    {
                        Console.Write("|" + map[i, j] + "|");
                    }

                    Console.Write("\n");
                }

                Console.Write("\n");
            }

            void Setup(ref int[,] map)
            {
                for (int i = 0; i < mapOG.GetLength(0); i++)
                {
                    for (int j = 0; j < mapOG.GetLength(1); j++)
                    {
                        if (map[i, j] == 0)
                        {
                            _entropy.Add((i, j), new List<int>());
                        }
                    }
                }
            }

            void GetEntropy(ref int[,] map, ref Dictionary<(int, int), List<int>> entropy)
            {
                foreach (var v in entropy)
                {
                    v.Value.Clear();
                    hit = true;

                    for (int i = 0; i < comp.components.Length; i++)
                    {
                        hit = true;
                        value = comp.components[i];

                        for (int j = 0; j < comp.rules.Length; j++)
                        {
                            if (!comp.rules[j](map, v.Key, value))
                            {
                                hit = false;
                                break;
                            }
                        }

                        if (hit)
                            v.Value.Add(value);
                    }
                }
            }

            void Reset()
            {
                _entropy = new Dictionary<(int row, int col), List<int>>();
                set = false;
                value = 0;
            }

        }
    }
}
