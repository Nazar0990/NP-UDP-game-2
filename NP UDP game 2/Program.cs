using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class RpsUdpClient
{
    const int Port = 9000;
    const string IP = "127.0.0.1";

    UdpClient client = new UdpClient();
    IPEndPoint server;

    int id;

    static void Main() => new RpsUdpClient().Run();

    void Run()
    {
        server = new IPEndPoint(IPAddress.Parse(IP), Port);

        Send("HELLO");

        IPEndPoint ep = new IPEndPoint(IPAddress.Any, 0);

        while (true)
        {
            string msg = Encoding.UTF8.GetString(client.Receive(ref ep));

            var p = msg.Split('|');
            string cmd = p[0];

            if (cmd == "YOU")
            {
                id = int.Parse(p[1]);
                Console.WriteLine("You are P" + id);
            }
            else if (cmd == "START")
            {
                Console.WriteLine("Game start. Rounds: " + p[1]);
            }
            else if (cmd == "ROUND")
            {
                int r = int.Parse(p[1]);
                string move = GetMove(r);

                Send($"MOVE|{id}|{r}|{move}");
            }
            else if (cmd == "RES")
            {
                Console.WriteLine($"Round {p[1]} | {p[2]} vs {p[3]} | {p[4]}");
                Console.WriteLine($"Score: {p[5]} - {p[6]}");
            }
            else if (cmd == "GAME")
            {
                Console.WriteLine($"FINAL: {p[1]} - {p[2]} | Winner: {p[3]}");
            }
            else if (cmd == "EXIT")
            {
                break;
            }
        }

        client.Close();
    }

    string GetMove(int r)
    {
        while (true)
        {
            Console.Write($"Round {r} (R/P/S): ");
            string x = Console.ReadLine().ToUpper();

            if (x == "R") return "ROCK";
            if (x == "P") return "PAPER";
            if (x == "S") return "SCISSORS";
        }
    }

    void Send(string msg)
    {
        byte[] d = Encoding.UTF8.GetBytes(msg);
        client.Send(d, d.Length, server);
    }
}