using System;

class Secondquest
{
    public void display()
    {
        int totalPower = 0;
        int maintenance = 0;
        int normal = 0;
        int energyEfficient = 0;

        for (int lightNo = 1; lightNo <= 30; lightNo++)
        {
            int power = 80 + (lightNo * 5);

            Console.Write("Street Light " + lightNo + " : " + power + " W - ");

            if (power > 180)
            {
                Console.WriteLine("Maintenance Required");
                maintenance++;
            }
            else if (power >= 140 && power <= 180)
            {
                Console.WriteLine("Normal Operation");
                normal++;
            }
            else
            {
                Console.WriteLine("Energy Efficient");
                energyEfficient++;
            }

            totalPower += power;
        }

        double averagePower = (double)totalPower / 30;

        Console.WriteLine("\n----- Summary -----");
        Console.WriteLine("Total Power Consumed : " + totalPower + " W");
        Console.WriteLine("Average Power Consumption : " + averagePower + " W");
        Console.WriteLine("Maintenance Required : " + maintenance);
        Console.WriteLine("Normal Operation : " + normal);
        Console.WriteLine("Energy Efficient : " + energyEfficient);
    }
}