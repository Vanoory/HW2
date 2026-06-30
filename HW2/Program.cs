//Завдання 1
Random rnd = new Random();

//Перший потік
Thread mainThreadA = new Thread(() =>
{
    Thread sub1 = new Thread(() =>
    {
        int duration = rnd.Next(5, 11);
        for (int sec = 1; sec <= duration; sec++)
        {
            Console.WriteLine($"I Child 1  | ID: {Thread.CurrentThread.ManagedThreadId} | State: {Thread.CurrentThread.ThreadState} | Seconds: {sec}");
            Thread.Sleep(1000);
        }
        Console.WriteLine("I Child 1 finished");
    });

    Thread sub2 = new Thread(() =>
    {
        int duration = rnd.Next(5, 11);
        for (int sec = 1; sec <= duration; sec++)
        {
            Console.WriteLine($"I Child 2  | ID: {Thread.CurrentThread.ManagedThreadId} | State: {Thread.CurrentThread.ThreadState} | Seconds: {sec}");
            Thread.Sleep(1000);
        }
        Console.WriteLine("I Child 2 finished");
    });

    sub1.Start();
    sub2.Start();

    int parentDuration = rnd.Next(5, 11);
    for (int sec = 1; sec <= parentDuration; sec++)
    {
        Console.WriteLine($"I Parent 1  | ID: {Thread.CurrentThread.ManagedThreadId} | State: {Thread.CurrentThread.ThreadState} | Seconds: {sec}");
        Thread.Sleep(1000);
    }

    sub1.Join();
    sub2.Join();
    Console.WriteLine("I Parent 1 finished");
});

//Другий потік
Thread mainThreadB = new Thread(() =>
{
    Thread sub3 = new Thread(() =>
    {
        int duration = rnd.Next(5, 11);
        for (int sec = 1; sec <= duration; sec++)
        {
            Console.WriteLine($"II Child 3 | ID: {Thread.CurrentThread.ManagedThreadId} | State: {Thread.CurrentThread.ThreadState} | Seconds: {sec}");
            Thread.Sleep(1000);
        }
        Console.WriteLine("II Child 3 finished");
    });

    Thread sub4 = new Thread(() =>
    {
        int duration = rnd.Next(5, 11);
        for (int sec = 1; sec <= duration; sec++)
        {
            Console.WriteLine($"II Child 4 | ID: {Thread.CurrentThread.ManagedThreadId} | State: {Thread.CurrentThread.ThreadState} | Seconds: {sec}");
            Thread.Sleep(1000);
        }
        Console.WriteLine("II Child 4 finished");
    });

    sub3.Start();
    sub4.Start();

    int parentDuration = rnd.Next(5, 11);
    for (int sec = 1; sec <= parentDuration; sec++)
    {
        Console.WriteLine($"II Parent 2 | ID: {Thread.CurrentThread.ManagedThreadId} | State: {Thread.CurrentThread.ThreadState} | Seconds: {sec}");
        Thread.Sleep(1000);
    }

    sub3.Join();
    sub4.Join();
    Console.WriteLine("II Parent 2 finished");
});

mainThreadA.Start();
mainThreadB.Start();
mainThreadA.Join();
mainThreadB.Join();

Console.WriteLine("All threads are finished");


//Завдання 2
for (int progress = 0; progress <= 100; progress++)
{
    int filled = progress / 5;
    Console.SetCursorPosition(0, 0);
    Console.Write("[");
    for (int j = 0; j < filled; j++)
    {
        Console.Write("=");
    }
    for (int j = filled; j < 20; j++)
    {
        Console.Write(" ");
    }
    Console.Write("]" + progress + "%");
    Thread.Sleep(1000);
}
Console.WriteLine("Done!");


//Завдання 3
object syncRoot = new object();

void DrawProgress(object? rowObj)
{
    int line = (int)rowObj;
    for (int progress = 0; progress <= 100; progress++)
    {
        int filled = progress / 5;
        lock (syncRoot)
        {
            Console.SetCursorPosition(0, line);
            Console.Write("[");
            for (int j = 0; j < filled; j++)
            {
                Console.Write("=");
            }
            for (int j = filled; j < 20; j++)
            {
                Console.Write(" ");
            }
            Console.Write("]" + progress + "%");
        }
        Thread.Sleep(400 / (line + 1));
    }
}

Thread bar0 = new Thread(DrawProgress);
Thread bar1 = new Thread(DrawProgress);
Thread bar2 = new Thread(DrawProgress);
Thread bar3 = new Thread(DrawProgress);
Thread bar4 = new Thread(DrawProgress);

bar0.Start(0);
bar1.Start(1);
bar2.Start(2);
bar3.Start(3);
bar4.Start(4);

bar0.Join();
bar1.Join();
bar2.Join();
bar3.Join();
bar4.Join();

Console.SetCursorPosition(0, 6);
Console.WriteLine("All progress bars finished");