Wizard wizardA = new Wizard("Harley", 20);
Wizard wizardB = new Wizard("Eudora", 30);

Console.WriteLine("Pertarungan Dimulai!!!\n");
wizardA.ShowStats();
wizardB.ShowStats();

wizardA.Attack(wizardB);
wizardB.Attack(wizardA);
wizardA.Attack(wizardB);
wizardB.Attack(wizardA);

Console.WriteLine("Pertarungan Berakhir!!!\n");
wizardA.ShowStats();
wizardB.ShowStats();

public class Wizard
{
    // Deklarasi Field
   public string Name;
    public int Energy;
    public int Damage;

    // Deklarasi constructor
    public Wizard(string name, int damage)
    {
        Name = name;
        Energy = 100;
        Damage = damage;

    }


    public void ShowStats()
    {
        Console.WriteLine("Statistik Wizard");
        Console.WriteLine($"Nama: {Name}, Energi: {Energy} \n");
    }

    public void Attack(Wizard wizardLawanobj)
    {
        //Mengurangi energi wizardLawanobj sebesar Damage
        wizardLawanobj.Energy -= Damage;
        Console.WriteLine($"{Name} menyerang {wizardLawanobj.Name}");
        Console.WriteLine($"Sisa Energi {wizardLawanobj.Name} adalah {wizardLawanobj.Energy} \n");
    }


    public void Heal()
    {
        if (Energy < 100)
        {
            Energy += 5;
            if (Energy > 100)
                Console.WriteLine($"{Name} melakukan heal! Energi sekarang: {Energy}");
        }
        else
        {
            Energy = 100;
            Console.WriteLine($"{Name} sudah mencapai maximal.");
        }
    }

}