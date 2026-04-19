using System;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        //1
        ResearchTeamCollection collection1 = new ResearchTeamCollection("Колекція 1");
        ResearchTeamCollection collection2 = new ResearchTeamCollection("Колекція 2");

        //2
        TeamsJournal journal1 = new TeamsJournal();
        TeamsJournal journal2 = new TeamsJournal();

        collection1.ResearchTeamAdded += journal1.HandleResearchTeamAdded;
        collection1.ResearchTeamInserted += journal1.HandleResearchTeamInserted;

        collection1.ResearchTeamAdded += journal2.HandleResearchTeamAdded;
        collection1.ResearchTeamInserted += journal2.HandleResearchTeamInserted;
        
        collection2.ResearchTeamAdded += journal2.HandleResearchTeamAdded;
        collection2.ResearchTeamInserted += journal2.HandleResearchTeamInserted;

        //3
        Console.WriteLine("Виконання змін у колекціях...\n");

        collection1.AddDefaults(); 
        collection2.AddDefaults();
        collection1.Remove(0); 

        ResearchTeam indexTeam = new ResearchTeam("Test1", "Test1", 55, TimeFrame.Year);
        collection1[0] = indexTeam;

        ResearchTeam insertTeamPresent = new ResearchTeam("Test2", "Test2", 101, TimeFrame.TwoYears);
        collection1.InsertAt(1, insertTeamPresent);

        ResearchTeam insertTeamAbsent = new ResearchTeam("Test3", "Test3", 999, TimeFrame.Long);
        collection2.InsertAt(100, insertTeamAbsent);

        //4
        Console.WriteLine(" *** Журнал 1 ****");
        Console.WriteLine(journal1.ToString());

        Console.WriteLine(" *** Журнал 2 ***");
        Console.WriteLine(journal2.ToString());
    }
}