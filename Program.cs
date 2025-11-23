using System;
using static System.Console;





    string TitleMan2 = @"
            ___  ___                _              _____ 
            │  ╲╱  │               (_)            ╱ __  ╲
            │ .  . │ __ _ _ __  ___ _  ___  _ __  `' ╱ ╱'
            │ │╲╱│ │╱ _` │ '_ ╲╱ __│ │╱ _ ╲│ '_ ╲   ╱ ╱  
            │ │  │ │ (_│ │ │ │ ╲__ ╲ │ (_) │ │ │ │.╱ ╱___
            ╲_│  │_╱╲__,_│_│ │_│___╱_│╲___╱│_│ │_│╲_____╱
                                    Divergent Interactive 2025
    ";
    Story(TitleMan2, 1);
    WriteLine("Press Space to Start!");
    

    while (ReadKey(true).Key != ConsoleKey.Spacebar) { }

    void Story(string text, int speed = 40)
    {
        foreach (char c in text)
        {
            Write(c);
            Thread.Sleep(speed);
        }
        WriteLine();
    }

    WriteLine();
    WriteLine();

    Story("Walking down a forest path ... ", 20);
    Thread.Sleep(1500);
    Story("A fog slowly starts to set in ...", 20);
    Thread.Sleep(1500);
    Story("So thick that you can only see a few feet ahead ...", 20);
    Thread.Sleep(1500);
    Story("Trusting the forest path, you continue on ...", 20);
    Thread.Sleep(1500);
    Story("Time seems to lose itself, a path with no end ...", 20);
    Thread.Sleep(1500);
    Story("As panic begins to set in, the fog begins to lift ...", 20);
    Thread.Sleep(1500);
    Story("In the fogs wake, you make out a Mansion", 20);
    Thread.Sleep(1500);
    Story("cradled by the forest ...", 20);
    Thread.Sleep(1500);
    Story("Now standing in front of this darkened ominous edifice,", 20);
    Thread.Sleep(1500);
    Story("covered in moss and leaves ...", 20);
    Thread.Sleep(1500);
    WriteLine();
    Story("Your eyes are drawn to the Mansion's door ...", 20);
    Thread.Sleep(1500);
    Story("You try and look away, but you are compelled, ensnared ...", 20);
    Thread.Sleep(1500);
    Story("Slowly gliding towards the blackened door, it begins to open ...", 20);
    Thread.Sleep(1500);
    Story("And your consciousness begins to fade .....", 75);
    Thread.Sleep(3000);
    WriteLine();
    Story("You awake laying upon the dusty floor of the Mansion's Foyer. ", 20);
    Thread.Sleep(1500);
    Story("Lifting yourself up from the ground ", 20);
    Thread.Sleep(1500);
    Story("you reach for the front door. ", 20);
    Thread.Sleep(1500);
    Story("It is locked, as if it were a solid object,", 20);
    Thread.Sleep(1500);
    WriteLine();
    Story("You are trapped, imprisoned, by some mystical force. ", 20);
    Thread.Sleep(1500);
    Story("There must be some way out!", 20);
    Thread.Sleep(1500);
    WriteLine();
    Story("Looking around the Mansion's Foyer", 20);
    Thread.Sleep(1500);
    Story("You see dingy shredded wallpaper, ", 20);
    Thread.Sleep(1500);
    Story("armchairs and endtables covered in dust and debris, ", 20);
    Thread.Sleep(1500);
    Story("with matted trash and broken glass strewn about the floor.", 20);
    Thread.Sleep(1500);
    WriteLine();
    Story("Over in the far corner of the room ", 20);
    Thread.Sleep(1500);
    Story("you see a corpse, long since decayed ", 20);
    Thread.Sleep(1500);
    Story("of a victim, that the Mansion consumed, ", 20);
    Thread.Sleep(1500);
    Story("but could not find their way out!", 20);
    Thread.Sleep(1500);
    WriteLine();
    Story("Suddenly you hear a deep guttural voice ", 20);
    Thread.Sleep(1500);
    Story("bellow throughout the Mansion!", 20);
    Thread.Sleep(1500);
    WriteLine();


    playerChar pc = new playerChar();
    statusChar();

    void statusChar()
    {


        Story("What is the name of the soul who dares ", 75);
        Story("to enter the Mansion?", 75);
        Thread.Sleep(2000);

        pc.Name = ReadLine() ?? "";

        Story("What is your Archetype? ...", 75);
        WriteLine();
        Story("1. Warrior: High health, steady damage.", 15);
        Story("2. Mage: Lower health, potential high damage.", 15);
        Story("3. Rogue: Medium health, low damage but 30% 2x damage.", 15);
        WriteLine();

        string? choiceArch = ReadLine();

        if (choiceArch == "1")
        {
            Warrior war = new Warrior();
        
            pc.Archetype = war.Archetype;
            pc.Health = war.Health;
            pc.weaponType = war.weaponType;
            pc.minDmg = war.minDmg;
            pc.maxDmg = war.maxDmg;
            pc.critChance = war.critChance;
            pc.critMult = war.critMult;
        }
        else if (choiceArch == "2")
        {
            Mage mg = new Mage();

            pc.Archetype = mg.Archetype;     
            pc.Health = mg.Health;
            pc.weaponType = mg.weaponType;
            pc.minDmg = mg.minDmg; 
            pc.maxDmg = mg.maxDmg; 
            pc.critChance = mg.critChance;
            pc.critMult = mg.critMult;
        }
        else if (choiceArch == "3")
        {
            Rogue rg = new Rogue();
        
            pc.Archetype = rg.Archetype;
            pc.Health = rg.Health;
            pc.weaponType = rg.weaponType;
            pc.minDmg = rg.minDmg;
            pc.maxDmg = rg.maxDmg;
            pc.critChance = rg.critChance;
            pc.critMult = rg.critMult;
        }
        else
        {
            Story("Invalid Archetype, try again.", 10);
            return;
        }

        Story($"{pc.Name}, you have choose the {pc.Archetype} Archetype!", 20);
        
        WriteLine();

        showStatus();

        WriteLine();
        
       
    }


    string MapDef = @"                 
                              /\                  
                     _       //\\       _        
                   _/|\_    //  \\    _/|\_       
                 _//___\\__//    \\__//___\\_   
               _//__[]__\\// [][] \\//__[]__\\_ 
              //____[]___//  [][]  \\___[]____\\
             //=========//==========\\=========\\
                || Bazaar |  ????  | Kitchen||
                ||        |        |        ||
                ||        |        |        ||
                ||---||---|---||---|---||---||
                || Bedroom| Atrium | Dining ||
                ||        =        =        ||
                ||        |        |        ||
                ||---||---|---||---|---||---||
                || Library| Foyer  |  Ball  ||
                ||        =    ,   =        ||
                ||        |   |*|  |        ||
                ||________|__||||__|________||         
                ============\\__//============
    ";

    string MapBall = @"                 
                              /\                  
                     _       //\\       _        
                   _/|\_    //  \\    _/|\_       
                 _//___\\__//    \\__//___\\_   
               _//__[]__\\// [][] \\//__[]__\\_ 
              //____[]___//  [][]  \\___[]____\\
             //=========//==========\\=========\\
                || Bazaar |  ????  | Kitchen||
                ||        |        |        ||
                ||        |        |        ||
                ||---||---|---||---|---||---||
                || Bedroom| Atrium | Dining ||
                ||        =        =        ||
                ||        |        |        ||
                ||---||---|---||---|---||---||
                || Library| Foyer  |  Ball  ||
                ||        =        =   ,    ||
                ||        |        |  |*|   ||
                ||________|__||||__|________||         
                ============\\__//============
    ";

    string MapDining = @"                 
                              /\                  
                     _       //\\       _        
                   _/|\_    //  \\    _/|\_       
                 _//___\\__//    \\__//___\\_   
               _//__[]__\\// [][] \\//__[]__\\_ 
              //____[]___//  [][]  \\___[]____\\
             //=========//==========\\=========\\
                || Bazaar |  ????  | Kitchen||
                ||        |        |        ||
                ||        |        |        ||
                ||---||---|---||---|---||---||
                || Bedroom| Atrium | Dining ||
                ||        =        =   ,    ||
                ||        |        |  |*|   ||
                ||---||---|---||---|---||---||
                || Library| Foyer  |  Ball  ||
                ||        =        =        ||
                ||        |        |        ||
                ||________|__||||__|________||         
                ============\\__//============
    ";

    string MapKitchen = @"                 
                              /\                  
                     _       //\\       _        
                   _/|\_    //  \\    _/|\_       
                 _//___\\__//    \\__//___\\_   
               _//__[]__\\// [][] \\//__[]__\\_ 
              //____[]___//  [][]  \\___[]____\\
             //=========//==========\\=========\\
                || Bazaar |  ????  | Kitchen||
                ||        |        |   ,    ||
                ||        |        |  |*|   ||
                ||---||---|---||---|---||---||
                || Bedroom| Atrium | Dining ||
                ||        =        =        ||
                ||        |        |        ||
                ||---||---|---||---|---||---||
                || Library| Foyer  |  Ball  ||
                ||        =        =        ||
                ||        |        |        ||
                ||________|__||||__|________||         
                ============\\__//============
    ";

    string MapLibrary = @"                 
                              /\                  
                     _       //\\       _        
                   _/|\_    //  \\    _/|\_       
                 _//___\\__//    \\__//___\\_   
               _//__[]__\\// [][] \\//__[]__\\_ 
              //____[]___//  [][]  \\___[]____\\
             //=========//==========\\=========\\
                || Bazaar |  ????  | Kitchen||
                ||        |        |        ||
                ||        |        |        ||
                ||---||---|---||---|---||---||
                || Bedroom| Atrium | Dining ||
                ||        =        =        ||
                ||        |        |        ||
                ||---||---|---||---|---||---||
                || Library| Foyer  |  Ball  ||
                ||    ,   =        =        ||
                ||   |*|  |        |        ||
                ||________|__||||__|________||         
                ============\\__//============
    ";

    string MapBedroom = @"                 
                              /\                  
                     _       //\\       _        
                   _/|\_    //  \\    _/|\_       
                 _//___\\__//    \\__//___\\_   
               _//__[]__\\// [][] \\//__[]__\\_ 
              //____[]___//  [][]  \\___[]____\\
             //=========//==========\\=========\\
                || Bazaar |  ????  | Kitchen||
                ||        |        |        ||
                ||        |        |        ||
                ||---||---|---||---|---||---||
                || Bedroom| Atrium | Dining ||
                ||   ,    =        =        ||
                ||  |*|   |        |        ||
                ||---||---|---||---|---||---||
                || Library| Foyer  |  Ball  ||
                ||        =        =        ||
                ||        |        |        ||
                ||________|__||||__|________||         
                ============\\__//============
    ";

    string MapBazaar = @"                 
                              /\                  
                     _       //\\       _        
                   _/|\_    //  \\    _/|\_       
                 _//___\\__//    \\__//___\\_   
               _//__[]__\\// [][] \\//__[]__\\_ 
              //____[]___//  [][]  \\___[]____\\
             //=========//==========\\=========\\
                || Bazaar |  ????  | Kitchen||
                ||    ,   |        |        ||
                ||   |*|  |        |        ||
                ||---||---|---||---|---||---||
                || Bedroom| Atrium | Dining ||
                ||        =        =        ||
                ||        |        |        ||
                ||---||---|---||---|---||---||
                || Library| Foyer  |  Ball  ||
                ||        =        =        ||
                ||        |        |        ||
                ||________|__||||__|________||         
                ============\\__//============
    ";

    string MapAtrium = @"                 
                              /\                  
                     _       //\\       _        
                   _/|\_    //  \\    _/|\_       
                 _//___\\__//    \\__//___\\_   
               _//__[]__\\// [][] \\//__[]__\\_ 
              //____[]___//  [][]  \\___[]____\\
             //=========//==========\\=========\\
                || Bazaar |  ????  | Kitchen||
                ||        |        |        ||
                ||        |        |        ||
                ||---||---|---||---|---||---||
                || Bedroom| Atrium | Dining ||
                ||        =    ,   =        ||
                ||        |   |*|  |        ||
                ||---||---|---||---|---||---||
                || Library| Foyer  |  Ball  ||
                ||        =        =        ||
                ||        |        |        ||
                ||________|__||||__|________||         
                ============\\__//============
    ";

    string MapBoss = @"                 
                              /\                  
                     _       //\\       _        
                   _/|\_    //  \\    _/|\_       
                 _//___\\__//    \\__//___\\_   
               _//__[]__\\// [][] \\//__[]__\\_ 
              //____[]___//  [][]  \\___[]____\\
             //=========//==========\\=========\\
                || Bazaar |  King  | Kitchen||
                ||        |    ,   |        ||
                ||        |   |*|  |        ||
                ||---||---|---||---|---||---||
                || Bedroom| Atrium | Dining ||
                ||        =        =        ||
                ||        |        |        ||
                ||---||---|---||---|---||---||
                || Library| Foyer  |  Ball  ||
                ||        =        =        ||
                ||        |        |        ||
                ||________|__||||__|________||         
                ============\\__//============
    ";

    string TheEnd = @"
    
             _____ _            _____          _ 
            |_   _| |          |  ___|        | |
              | | | |__   ___  | |__ _ __   __| |
              | | | '_ \ / _ \ |  __| '_ \ / _` |
              | | | | | |  __/ | |__| | | | (_| |
              \_/ |_| |_|\___| \____/_| |_|\__,_|
                                     
    ";


    ShowFoyer();

    void ShowFoyer()
    {
        while(true)
        {
        
        Story(MapDef, 1);
        WriteLine();
        Story("The Foyer, where many have entered", 10);
        Story("few have escaped!", 10);
        WriteLine();
        Story("Which room would you like to go?", 5);
        Story("1. Go to the Ballroom", 5);
        Story("2. Go to the Atrium", 5);
        Story("3. Go to the Library", 5);
        Story("4. Check your Status", 5);
        Story("5. Quit", 5);

        
        string? choice = ReadLine();

        if (choice == "1")
        {
        
            ShowBallroom();
            
        }
        else if (choice == "2")
        {
            ShowAtrium();
            
        }
            else if (choice == "3")
        {
            ShowLibrary();
            
        }
        else if (choice == "4")
            {
                showStatus();
            }
        else if (choice == "5")
            {
                ExitGame();
            }
        else
            {
                Story("That is not a choice, try again!", 5);
                Story("Press Space to Continue ...", 5);
                while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
            }
        }
    }


    void ShowBallroom()
    {
        WriteLine(MapBall);
        WriteLine();
        Story("You have entered the Ballroom.", 5);
        WriteLine();
        Story("The ballroom is a vast, dust choked chamber", 10);
        Story("where a once grand chandelier hangs crooked", 10);
        Story("its crystals clinking softly in the draft like distant whispers", 10);
        Story("Faded footprints linger on the warped wooden floorboards", 10);
        Story("circling as if some long forgotten dance never truly ended", 10);
        Story("Shadows gather in the corners unnaturally thick, watching, waiting", 10);
        Story("listening for the next trespasser to disturb their eternal waltz.", 10);
        Thread.Sleep(2000);
        Story("Press Space to Continue ...", 5);
        while (ReadKey(true).Key != ConsoleKey.Spacebar) { }


        MonsterEnc();

        BallSearch();    

        while(true)
        {
        Clear();
        WriteLine(MapBall);
        WriteLine();
        Story("1. Go to the Foyer", 5);
        Story("2. Go to the Dining room", 5);
        Story("3. Check your Status", 5);
        Story("4. Exit the game", 5);
        

        string? choice = ReadLine();

        if (choice == "1")
        {
            ShowFoyer();
            
        }
        else if (choice == "2")
        {
            ShowDining();       
        }
        else if (choice == "3")
        {
                showStatus();
        }
        else if (choice == "4")
        {
                ExitGame();
        }
        else
            {
                Story("That is not a choice, try again!", 5);
                Story("Press Space to Continue ...", 5);
                while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
            }
        }
    }

    void ShowAtrium()
    {
        WriteLine(MapAtrium);
        WriteLine();
        Story("You have entered the Atrium.", 5);
        WriteLine();
        Story("The Atrium is a grand, circular chamber", 20);
        Story("where marble statues stand like silent sentinels", 20);
        Story("circling the edge of the room", 20);
        Story("In the exact center sits a massive bronze mechanical device", 20);
        Story("its four rotating numeric dials cold to the touch", 20);
        Story("guarding an untold secret", 20);
        Story("Thick rods and gears extend from the machine into the northern doorway", 20);
        Story("locking it shut with an unforgiving mechanical grip", 20);
        Story("awaiting for the correct CODE", 20);
        Story("to breathe life into its ancient mechanisms", 20);
        WriteLine();
        Story("Press Space to Continue ...", 5);
        while (ReadKey(true).Key != ConsoleKey.Spacebar) { }


        MonsterEnc();

        AtriumSearch(); 

        while(true)
        {

        Clear();
        WriteLine(MapAtrium);
        WriteLine();
        Story("1. Go to the Foyer", 5);
        Story("2. Go to the Dining room", 5);
        Story("3. Go to the Bedroom", 5);
        Story("4. Check your Status", 5);
        Story("5. Quit", 5);
        Story("Option: Input the code to secret door:", 5);
        

        string? choice = ReadLine();

        if (choice == "1")
        {
            ShowFoyer();
            
        }
        else if (choice == "2")
        {
            ShowDining();            
        }
        else if (choice == "3")
        {
            ShowBedroom();            
        }
        else if (choice == "4")
        {
            showStatus();
        }
        else if (choice == "5")
        {
            ExitGame();
        }
        else if (choice == "1940")
        {
            ShowKing();            
        }
        else
        {
            Story("That is not a choice, try again!", 5);
            Story("Press Space to Continue ...", 5);
            while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
        }
        }
    }

    void ShowDining()
    {
        WriteLine(MapDining);
        WriteLine();
        Story("You have entered the Dining room.", 5);
        WriteLine();
        Story("The dining room holds a long, grand table", 20);
        Story("covered in dusty plates and half fallen silverware", 20);
        Story("as if a feast ended abruptly", 20);
        Story("Faded banners hang from the ceiling", 20);
        Story("swaying slightly in the stale air", 20);
        Story("The portraits along the walls seem to watch you", 20);
        Story("their eyes dim but unsettlingly alert", 20);
        WriteLine();
        Story("Press Space to Continue ...", 5);
        while (ReadKey(true).Key != ConsoleKey.Spacebar) { }


        MonsterEnc();

        DiningSearch(); 

        while(true)
        {

        Clear();
        WriteLine(MapDining);   
        WriteLine();
        Story("1. Go to the Atrium", 5);
        Story("2. Go to the Ballroom", 5);
        Story("3. Go to the Kitchen", 5);
        Story("4. Check your status", 5);
        Story("5. Quit", 5);
        
        string? choice = ReadLine();

        if (choice == "1")
        {
            ShowAtrium();
            
        }
        else if (choice == "2")
        {
            ShowBallroom();
            
        }
        else if (choice == "3")
        {
            ShowKitchen();           
        }
        else if (choice == "4")
        {
            showStatus();
        }
        else if (choice == "5")
        {
            ExitGame();
        }
        else
        {
            Story("That is not a choice, try again!", 5);
            Story("Press Space to Continue ...", 5);
            while (ReadKey(true).Key != ConsoleKey.Spacebar) { }        
        }
        }
    }

    void ShowKitchen()
    {
        WriteLine(MapKitchen);
        WriteLine();
        Story("You have entered the Kitchen.", 5);
        WriteLine();
        Story("The kitchen is a wreck of overturned", 20);
        Story("pots and broken dishes", 20);
        Story("as if something violent tore through it", 20);
        Story("A frying pan and wooden spatula", 20);
        Story("dance over an unlight oven in mid air", 20);
        Story("The chef's ghost still as diligent and loyal even after death", 20);
        Story("A faint, burnt smell lingers", 20);
        Story("of something long dead, but not yet gone.", 20);
        WriteLine();
        Story("Press Space to Continue ...", 5);
        while (ReadKey(true).Key != ConsoleKey.Spacebar) { }


        MonsterEnc();

        KitchenSearch(); 

        while(true)
        {

        Clear();
        WriteLine(MapKitchen);
        WriteLine();
        Story("1. Go to the Dining room", 5);
        Story("2. Check your Status", 5);
        Story("3. Quit", 5);
        
        
        
        string? choice = ReadLine();

        if (choice == "1")
        {
            ShowDining();
            
        }
        else if (choice == "2")
        {
            showStatus();
        }
        else if (choice == "3")
        {
            ExitGame();
        }
    
        else
        {
            Story("That is not a choice, try again!", 5);
            Story("Press Space to Continue ...", 5);
            while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
        }
        }
    }

    void ShowBedroom()
    {
        WriteLine(MapBedroom);
        WriteLine();
        Story("You have entered the Master Bedroom.", 5);
        WriteLine();
        Story("The master bedroom holds a grand canopy bed", 20);
        Story("now draped in torn, dusty fabric", 20);
        Story("The air feels unnaturally still", 20);
        Story("as if the room is holding its breath", 20);
        Story("A grand cracked silver mirror reflects the space", 20);
        Story("but the shadows inside it never sit quite still", 20);
        WriteLine();
        Story("Press Space to Continue ...", 5);
        while (ReadKey(true).Key != ConsoleKey.Spacebar) { }


        MonsterEnc();

        BedroomSearch();

        while(true)
        {

        Clear();
        WriteLine(MapBedroom);
        WriteLine();
        Story("1. Go to the Atrium", 5);
        Story("2. Go to the Library", 5);
        Story("3. Go to the Bazaar", 5);
        Story("4. Check your Status", 5);
        Story("5. Quit", 5);
        
        string? choice = ReadLine();

        if (choice == "1")
        {
            ShowAtrium();
            
        }
        else if (choice == "2")
        {
            ShowLibrary();
            
        }
        else if (choice == "3")
        {
            ShowBazaar();           
        }
        else if (choice == "4")
        {
            showStatus();
        }
        else if (choice == "5")
        {
            ExitGame();
        }
        else
        {
            Story("That is not a choice, try again!", 5);
            Story("Press Space to Continue ...", 5);
            while (ReadKey(true).Key != ConsoleKey.Spacebar) { }        
        }
        }
    }

    void ShowBazaar()
    {
        WriteLine(MapBazaar);
        WriteLine();
        Story("You have entered the Bazaar.", 5);
        WriteLine();
        Story("The bazaar hosts a wide hallway of empty stalls", 20);
        Story("torn awnings that hang like forgotten flags", 20);
        Story("Cold lanterns line the path, flickering only when you’re not looking", 20);
        Story("A ghostly merchant appears at the far stall", 20);
        Story("but vanishes into the wall the moment you approach", 20);
        WriteLine();
        Story("Press Space to Continue ...", 5);
        while (ReadKey(true).Key != ConsoleKey.Spacebar) { }


        MonsterEnc();

        BazaarSearch();

        while(true)
        {

        Clear();
        WriteLine(MapBazaar);
        WriteLine();
        Story("1. Go to the Bedroom", 5);
        Story("2. Check your Status", 5);
        Story("3. Exit the game", 5);
        
        
        string? choice = ReadLine();

        if (choice == "1")
        {
            ShowBedroom();
            
        }
        else if (choice == "2")
        {
            showStatus();
        }
        else if (choice == "3")
        {
            ExitGame();
        }
        else
        {
            Story("That is not a choice, try again!", 5);
            Story("Press Space to Continue ...", 5);
            while (ReadKey(true).Key != ConsoleKey.Spacebar) { }        
        }
        }
    }

    void ShowLibrary()
    {
        WriteLine(MapLibrary);
        WriteLine();
        Story("You have entered the Library.", 5);
        WriteLine();
        Story("The library is packed with towering shelves", 20);
        Story("decaying books that whisper when no one is speaking", 20);
        Story("occasionally, a book will fly off the shelves", 20);
        Story("flapping it's covers like wings", 20);
        Story("as if it were an owl caught in a barn", 20);
        Story("A ladder occasionally slides on its own", 20);
        Story("as if an unseen reader is still ", 20);
        Story("searching for a final page", 20);
        WriteLine();

        Story("Press Space to Continue ...", 5);
        while (ReadKey(true).Key != ConsoleKey.Spacebar) { }


        MonsterEnc();

        LibrarySearch();

        while(true)
        {

        Clear();
        WriteLine(MapLibrary);
        WriteLine();
        Story("1. Go to the Foyer", 5);
        Story("2. Go to the Bedroom", 5);
        Story("3. Check your Status", 5);
        Story("4. Exit the game", 5);
        

        string? choice = ReadLine();

        if (choice == "1")
        {
            ShowFoyer();
            break;
        }
        else if (choice == "2")
        {
            ShowBedroom();       
        }
        else if (choice == "3")
        {
            showStatus();
        }
            else if (choice == "4")
        {
            ExitGame();
        }
        else
        {
                Story("That is not a choice, try again!", 5);
                Story("Press Space to Continue ...", 5);
                while (ReadKey(true).Key != ConsoleKey.Spacebar) { }           
        }
        }
    }


    void ShowKing()
    {
        WriteLine(MapBoss);
        WriteLine();
        Story("You have entered the Throne Room.", 5);
        WriteLine();
        Story("The throne room is vast and silent", 20);
        Story("cracked pillars and torn banners framing", 20);
        Story("a single throne made of tangled bone", 20);
        Story("The Skeleton King sits upon it", 20);
        Story("wearing a golden crown set with softly glowing gems", 20);
        Story("The air feels wrong here, almost alive", 20);
        Story("as if the crown itself is powering", 20);
        Story("the mansion’s entire haunting illusion", 20);
        WriteLine();

        Story("Press Space to Continue ...", 5);
        while (ReadKey(true).Key != ConsoleKey.Spacebar) { }

        while(true)
        {
            
            Clear();
            WriteLine(MapBoss);   
            WriteLine();
            Story("1. Go back to the Atrium", 5);
            Story("2. Take the crown.", 5);
            Story("3. Check your Status", 5);
            Story("4. Exit the game", 5);
            

            string? choice = ReadLine();

            if (choice == "1")
            {
                ShowAtrium();
                break;
            }
            else if (choice == "2")
            {
                SkeletonKingEnc();
                

                

            }
            else if (choice == "3")
            {
                showStatus();
            }
            else if (choice == "4")
            {
                ExitGame();
            }
            else
            {
                Story("That is not a choice, try again!", 5);
                Story("Press Space to Continue ...", 5);
                while (ReadKey(true).Key != ConsoleKey.Spacebar) { }            
            }
        }
    }

    // *** Section for Functions ***

    //Function for Monster Encounters
    void MonsterEnc()
    {
        
        string heroArch = pc.Archetype;
        string heroName = pc.Name;
        int heroHealth = pc.Health;
        string heroWeapon = pc.weaponType;
        int heroMinDmg = pc.minDmg;
        int heroMaxDmg = pc.maxDmg;
        double heroCritChance = pc.critChance;
        double heroCritMult = pc.critMult;
        
        string mobName ="";
        int mobHealth = 0;
        int mobMinDmg = 0;
        int mobMaxDmg = 0;

        Random dice = new Random();
        int roll = dice.Next(1, 101);

        if(roll <= 30)
        {
        Skeleton sk = new Skeleton();
        mobName = sk.Name;
        mobHealth = sk.Health;
        mobMinDmg = sk.minDmg;
        mobMaxDmg = sk.maxDmg;
        }
        else if (roll >= 31  && roll <= 66)
        {
        Goblin gob = new Goblin();
        mobName = gob.Name;
        mobHealth = gob.Health;
        mobMinDmg = gob.minDmg;
        mobMaxDmg = gob.maxDmg;
        }
        else
        {
            Gargoyle gar = new Gargoyle();
            mobName = gar.Name;
            mobHealth = gar.Health;
            mobMinDmg = gar.minDmg;
            mobMaxDmg = gar.maxDmg;
        }


        WriteLine();
        Story($"{heroName} the {heroArch} has encountered a {mobName}!", 10);
        WriteLine();


        while(heroHealth > 0 && mobHealth > 0)
        {
            Story("\nWhat will you do?", 5);
            Story("1. Attack", 5);
            Story("2. Flee", 5);
            Story("Choice: ", 5);
            WriteLine();
            string? choice = ReadLine();

            // Validate input
            if (choice != "1" && choice != "2")
            {
                Story("Invalid choice. Try again.", 5);
                continue;
            }

            if (choice == "2")
            {
                Story("You fled from battle! Combat ends.", 5);
                return; 
            }
        
            int playerCalcDmg;
            string crithit = "";

            double critroll = dice.NextDouble();
            int roll2 = dice.Next(heroMinDmg, heroMaxDmg);

            if (critroll <= heroCritChance)
            {
                crithit = "a CRITICAL HIT! with ";
                playerCalcDmg = (int)(heroCritMult * roll2);
            }
            else
            {
                crithit = "";
                playerCalcDmg = roll2;
            }

            mobHealth -= playerCalcDmg;

            Story($"{heroName} the {heroArch} attacks the {mobName} with a {heroWeapon}!", 5);
            Story($"Causing {crithit}{playerCalcDmg} damage!", 5);
            WriteLine();
            Story($"The {mobName} now has {mobHealth} HP", 5);
            WriteLine();

            int roll3 = dice.Next(mobMinDmg, mobMaxDmg);
            heroHealth -= roll3;
            Story($"The {mobName} attacks {heroName} for {roll3} damage!", 5);
            Story($"{heroName} now has {heroHealth} HP!", 5);
            WriteLine();
        }

        if(mobHealth <= 0 && heroHealth > 0)
            {
            Story($"{heroName} you have defeated the {mobName} with a {heroWeapon}!", 5);
            WriteLine();
            }
        else if(heroHealth <= 0)
            {
            Story($"{heroName} the {heroArch} you have been defeated by the {mobName}!", 5);
            WriteLine();
            ExitGame();
            }
            else if(mobHealth <=0 && heroHealth <= 0)
            {
            Story($"{heroName} the {heroArch} you have been defeated by the {mobName}!", 5);
            WriteLine();
            ExitGame();
            }
            else{}
        
        Story($"{heroName} has won the battle", 5);
        WriteLine();
        Story("Press Space to continue.", 5);
        while (ReadKey(true).Key != ConsoleKey.Spacebar) { }

    }

    void SkeletonKingEnc()
    {
        Random dice = new Random();
        SkeletonKing King = new SkeletonKing();

        string heroArch = pc.Archetype;
        string heroName = pc.Name;
        int heroHealth = pc.Health;
        string heroWeapon = pc.weaponType;
        int heroMinDmg = pc.minDmg;
        int heroMaxDmg = pc.maxDmg;
        double heroCritChance = pc.critChance;
        double heroCritMult = pc.critMult;
        
        string NameKing = King.Name;
        int HealthKing = King.Health;
        string weaponTypeKing = King.weaponType;
        int minDmgKing = King.minDmg;
        int maxDmgKing = King.maxDmg;

        


        WriteLine();
        Story($"{heroName} the {heroArch} has encountered the {NameKing}!", 5);
        WriteLine();


        while(heroHealth > 0 && HealthKing > 0)
        {
            Story("\nWhat will you do?", 5);
            Story("1. Attack", 5);
            Story("2. Flee", 5);
            Story("Choice: ", 5);
            WriteLine();
            string? choice = ReadLine();

            // Validate input
            if (choice != "1" && choice != "2")
            {
                Story("Invalid choice. Try again.", 5);
                continue;
            }

            if (choice == "2")
            {
                Story("You fled from battle! Combat ends.", 5);
                return; 
            }
        
            int playerCalcDmg;
            string crithit = "";

            double critroll = dice.NextDouble();
            int roll2 = dice.Next(heroMinDmg, heroMaxDmg);

            if (critroll <= heroCritChance)
            {
                crithit = "a CRITICAL HIT! with ";
                playerCalcDmg = (int)(heroCritMult * roll2);
            }
            else
            {
                crithit = "";
                playerCalcDmg = roll2;
            }

            HealthKing -= playerCalcDmg;

            Story($"{heroName} the {heroArch} attacks the {NameKing} with a {heroWeapon}!", 5);
            Story($"Causing {crithit}{playerCalcDmg} damage!", 5);
            WriteLine();
            Story($"The {NameKing} now has {HealthKing} HP", 5);
            WriteLine();

            int roll3 = dice.Next(minDmgKing, maxDmgKing);
            heroHealth -= roll3;
            Story($"The {NameKing} attacks {heroName} ", 5);
            Story($"with his {weaponTypeKing} for {roll3} damage!", 5);
            Story($"{heroName} now has {heroHealth} HP!", 5);
            WriteLine();
        }

        if(HealthKing <= 0)
            {
            Story($"{heroName} you have defeated the {NameKing} with a {heroWeapon}!", 5);
            WriteLine();
            Story("Press Space to Continue ... ", 5);
            while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
            
            EndGame();

            }
        else if(heroHealth <= 0)
            {
            Story($"{heroName} the {heroArch} you have been defeated by the {NameKing}!", 5);
            WriteLine();
            ExitGame();
            }
            else if(HealthKing <=0 && heroHealth <= 0)
            {
            Story($"{heroName} the {heroArch} you have been defeated by the {NameKing}!", 5);
            WriteLine();
            ExitGame();
            }
            else{}
        
        Story($"{heroName} has won the battle", 5);
        WriteLine();
        Story("Press Space to continue.", 5);
        while (ReadKey(true).Key != ConsoleKey.Spacebar) { }

    }

    void BallSearch()
        {
            Random dice = new Random();
            string heroName = pc.Name; 

            WriteLine();
            Story($"{heroName} would you like to search the Ballroom? ", 5);
            Story("1. Search the Ballroom. ", 5);
            Story("2. Continue on your journey. ", 5);
            WriteLine();
            string? choice = ReadLine();

            if(choice == "1")
            {
                WriteLine();
                Story($"{heroName} begins to search the Ballroom", 5);
                WriteLine();
                Story("Press Space to continue!", 5);
                while (ReadKey(true).Key != ConsoleKey.Spacebar) { }

                int rollSearch = dice.Next(1, 101);

                if(rollSearch <= 33)
                {
                    WriteLine();
                    Story($"{heroName} finds a cracked crystal from the fallen chandelier ...", 5);
                    Thread.Sleep(2000);
                    Story($"but this will not help {heroName} in their quest.", 5);
                    WriteLine();
                    Story("Press Space to continue!", 5);
                    while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
                
                }
                else if(rollSearch >=34 && rollSearch <= 66)
                {
                    WriteLine();
                    Story($"{heroName} finds a dusty dance card with the names scratched out ...");
                    Thread.Sleep(2000);
                    Story($"but this will not help {heroName} in their quest.", 5);
                    WriteLine();
                    Story("Press Space to continue!", 5);
                    while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
                    
                }
                else if(rollSearch >= 67 && rollSearch <= 94)
                {
                    WriteLine();
                    Story($"{heroName} finds a silver cufflink engraved with unfamiliar initials", 5);
                    Thread.Sleep(2000);
                    Story($"but this will not help {heroName} in their quest.", 5);
                    WriteLine();
                    Story("Press Space to continue!", 5);
                    while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
                }
                else if(rollSearch >=95 && rollSearch <= 101)
                {
                    WriteLine();
                    Story($"{heroName} finds a torn ribbon from an old ballroom dress ...", 5);
                    Thread.Sleep(2000);
                    Story("on the ribbons tattered end the number 1940 is barely legible ...", 5);
                    Story($"This will help {heroName} in their quest.", 5);
                    WriteLine();
                    Story("Press Space to continue!", 5);
                    while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
                }
                else
                {
                    Story("That is not a choice, try again!", 5);
                    Story("Press Space to Continue ...", 5);
                    while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
                }
            }
            else if (choice == "2")
            {
                
            }
            else {}
        }

        void AtriumSearch()
        {
            Random dice = new Random();
            string heroName = pc.Name; 

            WriteLine();
            Story($"{heroName} would you like to search the Atrium? ", 5);
            Story("1. Search the Atrium. ", 5);
            Story("2. Continue on your journey. ", 5);
            WriteLine();
            string? choice = ReadLine();

            if(choice == "1")
            {
                WriteLine();
                Story($"{heroName} begins to search the Atrium", 5);
                WriteLine();
                Story("Press Space to continue!", 5);
                while (ReadKey(true).Key != ConsoleKey.Spacebar) { }

                int rollSearch = dice.Next(1, 101);

                if(rollSearch <= 33)
                {
                    WriteLine();
                    Story($"{heroName} finds a small marble shard chipped from one of the statues", 5);
                    Thread.Sleep(2000);
                    Story($"but this will not help {heroName} in their quest.", 5);
                    WriteLine();
                    Story("Press Space to continue!", 5);
                    while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
                
                }
                else if(rollSearch >=34 && rollSearch <= 66)
                {
                    WriteLine();
                    Story($"{heroName} finds a metal gear that must have fallen from the central device", 5);
                    Thread.Sleep(2000);
                    Story($"but this will not help {heroName} in their quest.", 5);
                    WriteLine();
                    Story("Press Space to continue!", 5);
                    while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
                    
                }
                else if(rollSearch >= 67 && rollSearch <= 94)
                {
                    WriteLine();
                    Story($"{heroName} finds a faded slip of paper with half of a code scribbled on it", 5);
                    Thread.Sleep(2000);
                    Story($"but this will not help {heroName} in their quest.", 5);
                    WriteLine();
                    Story("Press Space to continue!", 5);
                    while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
                }
                else if(rollSearch >=95 && rollSearch <= 101)
                {
                    WriteLine();
                    Story($"{heroName} finds a bronze dial cover etched with strange markings", 5);
                    Thread.Sleep(2000);
                    Story("scraped into its side you make out 1940", 5);
                    Story($"This will help {heroName} in their quest.", 5);
                    WriteLine();
                    Story("Press Space to continue!", 5);
                    while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
                }
                else
                {
                    Story("That is not a choice, try again!", 5);
                    Story("Press Space to Continue ...", 5);
                    while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
                }
            }
            else if (choice == "2")
            {
                
            }
            else {}
        }

        void DiningSearch()
        {
            Random dice = new Random();
            string heroName = pc.Name; 

            WriteLine();
            Story("Would you like to search the Diningroom? ", 5);
            Story("1. Search the Diningroom. ", 5);
            Story("2. Continue on your journey. ", 5);
            WriteLine();
            string? choice = ReadLine();

            if(choice == "1")
            {
                WriteLine();
                Story($"{heroName} begins to search the Diningroom", 5);
                WriteLine();
                Story("Press Space to continue!", 5);
                while (ReadKey(true).Key != ConsoleKey.Spacebar) { }

                int rollSearch = dice.Next(1, 101);

                if(rollSearch <= 33)
                {
                    WriteLine();
                    Story($"{heroName} finds a cracked porcelain plate with an ornate crest", 5);
                    Thread.Sleep(2000);
                    Story($"but this will not help {heroName} in their quest.", 5);
                    WriteLine();
                    Story("Press Space to continue!", 5);
                    while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
                
                }
                else if(rollSearch >=34 && rollSearch <= 66)
                {
                    WriteLine();
                    Story($"{heroName} finds a tarnished silver fork frozen mid-meal", 5);
                    Thread.Sleep(2000);
                    Story($"but this will not help {heroName} in their quest.", 5);
                    WriteLine();
                    Story("Press Space to continue!", 5);
                    while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
                    
                }
                else if(rollSearch >= 67 && rollSearch <= 94)
                {
                    WriteLine();
                    Story($"{heroName} finds a torn piece of a velvet banner lying near the table", 5);
                    Thread.Sleep(2000);
                    Story($"but this will not help {heroName} in their quest.", 5);
                    WriteLine();
                    Story("Press Space to continue!", 5);
                    while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
                }
                else if(rollSearch >=95 && rollSearch <= 101)
                {
                    WriteLine();
                    Story($"{heroName} finds a dusty golden chalice with dried, dark stains", 5);
                    Thread.Sleep(2000);
                    Story("embossed on the rim of the end chalice is inscribed 1940", 5);
                    Story($"This will aid {heroName} in their quest.", 5);
                    WriteLine();
                    Story("Press Space to continue!", 5);
                    while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
                }
                else
                {
                    Story("That is not a choice, try again!", 5);
                    Story("Press Space to Continue ...", 5);
                    while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
                }
            }
            else if (choice == "2")
            {
                
            }
            else {}
        }

        void KitchenSearch()
        {
            Random dice = new Random();
            string heroName = pc.Name; 

            WriteLine();
            Story("Would you like to search the Kitchen? ", 5);
            Story("1. Search the Kitchen. ", 5);
            Story("2. Continue on your journey. ", 5);
            WriteLine();
            string? choice = ReadLine();

            if(choice == "1")
            {
                WriteLine();
                Story($"{heroName} begins to search the Kitchen", 5);
                WriteLine();
                Story("Press Space to continue!", 5);
                while (ReadKey(true).Key != ConsoleKey.Spacebar) { }

                int rollSearch = dice.Next(1, 101);

                if(rollSearch <= 33)
                {
                    WriteLine();
                    Story($"{heroName} finds a scorched recipe page curled on the floor.", 5);
                    Thread.Sleep(2000);
                    Story($"but this will not help {heroName} in their quest.", 5);
                    WriteLine();
                    Story("Press Space to continue!", 5);
                    while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
                
                }
                else if(rollSearch >=34 && rollSearch <= 66)
                {
                    WriteLine();
                    Story($"{heroName} finds an old pot still warm, though no fire burns", 5);
                    Thread.Sleep(2000);
                    Story($"but this will not help {heroName} in their quest.", 5);
                    WriteLine();
                    Story("Press Space to continue!", 5);
                    while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
                    
                }
                else if(rollSearch >= 67 && rollSearch <= 94)
                {
                    WriteLine();
                    Story($"{heroName} finds a rusted knife lodged in a cutting board", 5);
                    Thread.Sleep(2000);
                    Story($"but this will not help {heroName} in their quest.", 5);
                    WriteLine();
                    Story("Press Space to continue!", 5);
                    while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
                }
                else if(rollSearch >=95 && rollSearch <= 101)
                {
                    WriteLine();
                    Story($"{heroName} finds a broken jar with spilled dried nuts and candys", 5);
                    Thread.Sleep(2000);
                    Story("painted on the side of the broken jar is 1940", 5);
                    Story($"this will help {heroName} in their quest.", 5);
                    WriteLine();
                    Story("Press Space to continue!", 5);
                    while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
                }
                else
                {
                    Story("That is not a choice, try again!", 5);
                    Story("Press Space to Continue ...", 5);
                    while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
                }
            }
            else if (choice == "2")
            {
                
            }
            else {}
        }

        void BedroomSearch()
        {
            Random dice = new Random();
            string heroName = pc.Name; 

            WriteLine();
            Story("Would you like to search the Bedroom? ", 5);
            Story("1. Search the Bedroom. ", 5);
            Story("2. Continue on your journey. ", 5);
            WriteLine();
            string? choice = ReadLine();

            if(choice == "1")
            {
                WriteLine();
                Story($"{heroName} begins to search the Bedroom", 5);
                WriteLine();
                Story("Press Space to continue!", 5);
                while (ReadKey(true).Key != ConsoleKey.Spacebar) { }

                int rollSearch = dice.Next(1, 101);

                if(rollSearch <= 33)
                {
                    WriteLine();
                    Story($"{heroName} finds a torn piece of the canopy’s faded curtain", 5);
                    Thread.Sleep(2000);
                    Story($"but this will not help {heroName} in their quest.", 5);
                    WriteLine();
                    Story("Press Space to continue!", 5);
                    while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
                
                }
                else if(rollSearch >=34 && rollSearch <= 66)
                {
                    WriteLine();
                    Story($"{heroName} finds a cracked mirror shard reflecting nothing behind you", 5);
                    Thread.Sleep(2000);
                    Story($"but this will not help {heroName} in their quest.", 5);
                    WriteLine();
                    Story("Press Space to continue!", 5);
                    while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
                    
                }
                else if(rollSearch >= 67 && rollSearch <= 94)
                {
                    WriteLine();
                    Story($"{heroName} finds an old perfume bottle, still faintly fragrant", 5);
                    Thread.Sleep(2000);
                    Story($"but this will not help {heroName} in their quest.", 5);
                    WriteLine();
                    Story("Press Space to continue!", 5);
                    while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
                }
                else if(rollSearch >=95 && rollSearch <= 101)
                {
                    WriteLine();
                    Story($"{heroName} finds a old matted pillow laying upon the bed", 5);
                    Thread.Sleep(2000);
                    Story($"on the tag of the pillow {heroName} can faintly make out, 1940", 5);
                    Story($"this will help {heroName} in their quest.", 5);
                    WriteLine();
                    Story("Press Space to continue!", 5);
                    while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
                }
                else
                {
                    Story("That is not a choice, try again!", 5);
                    Story("Press Space to Continue ...", 5);
                    while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
                }
            }
            else if (choice == "2")
            {
                
            }
            else {}
        }

    void BazaarSearch()
        {
            Random dice = new Random();
            string heroName = pc.Name; 

            WriteLine();
            Story("Would you like to search the Bazaar? ", 5);
            Story("1. Search the Bazaar. ", 5);
            Story("2. Continue on your journey. ", 5);
            WriteLine();
            string? choice = ReadLine();

            if(choice == "1")
            {
                WriteLine();
                Story($"{heroName} begins to search the Bazaar", 5);
                WriteLine();
                Story("Press Space to continue!", 5);
                while (ReadKey(true).Key != ConsoleKey.Spacebar) { }

                int rollSearch = dice.Next(1, 101);

                if(rollSearch <= 33)
                {
                    WriteLine();
                    Story($"{heroName} finds a torn awning scrap smelling faintly of incense", 5);
                    Thread.Sleep(2000);
                    Story($"but this will not help {heroName} in their quest.", 5);
                    WriteLine();
                    Story("Press Space to continue!", 5);
                    while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
                
                }
                else if(rollSearch >=34 && rollSearch <= 66)
                {
                    WriteLine();
                    Story($"{heroName} finds an empty coin pouch dropped near a stall", 5);
                    Thread.Sleep(2000);
                    Story($"but this will not help {heroName} in their quest.", 5);
                    WriteLine();
                    Story("Press Space to continue!", 5);
                    while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
                    
                }
                else if(rollSearch >= 67 && rollSearch <= 94)
                {
                    WriteLine();
                    Story($"{heroName} finds a ghostly price tag that vanishes as you pick it up", 5);
                    Thread.Sleep(2000);
                    Story($"but this will not help {heroName} in their quest.", 5);
                    WriteLine();
                    Story("Press Space to continue!", 5);
                    while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
                }
                else if(rollSearch >=95 && rollSearch <= 101)
                {
                    WriteLine();
                    Story($"{heroName} finds a faded vendor token with an unreadable symbol on one side", 5);
                    Thread.Sleep(2000);
                    Story($"{heroName} flips the coin over and 1940 is etched upon it's surface", 5);
                    Story($"this will help {heroName} in their quest.", 5);
                    WriteLine();
                    Story("Press Space to continue!", 5);
                    while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
                }
                else
                {
                    Story("That is not a choice, try again!", 5);
                    Story("Press Space to Continue ...", 5);
                    while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
                }
            }
            else if (choice == "2")
            {
                
            }
            else {}
        }

        void LibrarySearch()
        {
            Random dice = new Random();
            string heroName = pc.Name; 

            WriteLine();
            Story("Would you like to search the Library? ", 5);
            Story("1. Search the Library. ", 5);
            Story("2. Continue on your journey. ", 5);
            WriteLine();
            string? choice = ReadLine();

            if(choice == "1")
            {
                WriteLine();
                Story($"{heroName} begins to search the Library", 5);
                WriteLine();
                Story("Press Space to continue!", 5);
                while (ReadKey(true).Key != ConsoleKey.Spacebar) { }

                int rollSearch = dice.Next(1, 101);

                if(rollSearch <= 24)
                {
                    WriteLine();
                    Story($"{heroName} finds a bookmark shaped like an old iron key", 5);
                    Thread.Sleep(2000);
                    Story($"but this will not help {heroName} in their quest.", 5);
                    WriteLine();
                    Story("Press Space to continue!", 5);
                    while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
                
                }
                else if(rollSearch >=25 && rollSearch <= 49)
                {
                    WriteLine();
                    Story($"{heroName} finds a dusty quill that twitches when touched", 5);
                    Thread.Sleep(2000);
                    Story($"but this will not help {heroName} in their quest.", 5);
                    WriteLine();
                    Story("Press Space to continue!", 5);
                    while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
                    
                }
                else if(rollSearch >= 50 && rollSearch <= 74)
                {
                    WriteLine();
                    Story($"{heroName} finds a brittle page torn from an ancient book", 5);
                    Thread.Sleep(2000);
                    Story($"but this will not help {heroName} in their quest.", 5);
                    WriteLine();
                    Story("Press Space to continue!", 5);
                    while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
                }
                else if(rollSearch >=75 && rollSearch <= 101)
                {
                    WriteLine();
                    Story($"{heroName} finds a mostly intact copy of Plato's Repulic", 5);
                    Thread.Sleep(2000);
                    Story($"upon opening the book {heroName} finds a faded embossed seal", 5);
                    Story("with 1940 scribbled next to it", 5);
                    Story($"this will help {heroName} in their quest.", 5);
                    WriteLine();
                    Story("Press Space to continue!", 5);
                    while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
                }
                else
                {
                    Story("That is not a choice, try again!", 5);
                    Story("Press Space to Continue ...", 5);
                    while (ReadKey(true).Key != ConsoleKey.Spacebar) { }
                }
            }
            else if (choice == "2")
            {
                
            }
            else {}
        }

    

    void ExitGame()
    {
        WriteLine("Escape is only the beginning ...");
        Thread.Sleep(1000);
        Environment.Exit(0); 
    }

    void showStatus()
    {

        Story("******************************", 5);
        WriteLine();
        Story($"Name      :{pc.Name}", 5);
        Story($"Archetype :{pc.Archetype}", 5);
        Story($"Health    :{pc.Health}", 5);
        Story($"Weapon    :{pc.weaponType}", 5);
        Story($"minDmg    :{pc.minDmg}", 5);
        Story($"maxDmg    :{pc.maxDmg}", 5);
        Story($"critChance:{pc.critChance}", 5);
        Story($"critMult  :{pc.critMult}", 5); 
        WriteLine();
        Story("******************************", 5);
        WriteLine();
        Story("Press Space to continue!", 5);
        WriteLine();

        while (ReadKey(true).Key != ConsoleKey.Spacebar) { } 
    }

    void EndGame()
    {
        string heroName;
        string heroWeapon;

        heroName = pc.Name;
        heroWeapon = pc.weaponType;

        Story("The Skeleton King collapses in a clattering heap ", 10);
        Story("ribs and the Crown crashing against the bone woven throne ", 10);
        Story("Dust sweeps across the marble floor ", 10);
        Story("His golden Crown alive with those eerie, glowing gems ", 10);
        Story("tumbles loose, ringing sharply ", 10);
        Story($"rolls to a stop at the {heroName}'s feet ", 10);
        WriteLine();
        Thread.Sleep(2000);
        Story("A whisper curls up from it, thin and alluring ", 10);
        Story($"threading into {heroName}'s thoughts ", 10);
        Story("Pick me up ", 10);
        Story("Place me upon your brow ", 10);
        Story("Rule as he once ruled… ", 10);
        WriteLine();
        Thread.Sleep(2000);
        Story("But as the crown calls, ", 10);
        Story("the room around the hero begins to dissolve", 10);
        Story("Marble pillars crumble into fog ", 10);
        Story("The ceiling fractures into ribbons of fading illusion ", 10);
        Story("The long hall collapses into drifting, weightless fragments until ", 10);
        Story("in the thinning haze, the true world is revealed ", 10);
        WriteLine();
        Thread.Sleep(2000);
        Story("a shimmering portal sitting exactly ", 10);
        Story("where the Throne had been all along ", 10);
        WriteLine();
        Thread.Sleep(2000);
        Story($"{heroName} steps over the crown without hesitation ", 10);
        Story("refusing its pull ", 10);
        Story($"With one final swing of {heroName}'s {heroWeapon} to clear the fog ", 10);
        Story($"{heroName} steps through the portal and into the open forest air ", 10);
        Story($"{heroName} feels the sun touching their skin ", 10);
        Story("threw the holes in the canopy ", 10);
        Story("the day is beautiful and clear ", 10);
        Story($"And {heroName} realizes the Mansion had always been perched ", 10);
        Story("just beyond the treeline of their own village ", 10);
        WriteLine();
        Thread.Sleep(2000);
        Story("Turning back for one last look ...", 25);
        WriteLine();
        Thread.Sleep(1000);
        Story("There is nothing", 25);
        WriteLine();
        Thread.Sleep(1000);
        Story("No Throne", 25);
        WriteLine();
        Thread.Sleep(1000);
        Story("No Fog", 25);
        WriteLine();
        Thread.Sleep(1000);
        Story("No Mansion", 25);
        WriteLine();
        Thread.Sleep(1000);
        Story("And No Crown .....", 40);
        WriteLine();
        Thread.Sleep(1000);
        Story("Only the quiet Forest ", 25);
        Story("and the road back Home.", 25);
        Thread.Sleep(3000);
        WriteLine();
        WriteLine();
        WriteLine();
        Story(TheEnd, 1);
        Thread.Sleep(5000);
        WriteLine();
        WriteLine();
        WriteLine();
        Story("Art & ASCII Design:", 5);
        Story("Dean Stogdill", 5);
        WriteLine();
        Story("Programming:", 5);
        Story("Dean Stogdill", 5);
        WriteLine();
        Story("Story & Worldbuilding:", 5);
        Story("Dean Stogdill", 5);
        WriteLine();
        Story("Level Design:", 5);
        Story("Dean Stogdill", 5);
        WriteLine();
        Story("Quality Assurance & Playtesting:", 5);
        Story("Dean Stogdill", 5);
        WriteLine();
        Thread.Sleep(1000);
        Story("Special Thanks", 5);
        Story("The Staff at Code:Louisville", 5);
        Story("The Internet", 5);
        WriteLine();
        Thread.Sleep(1000);
        Story("Dedicated To", 5);
        Story("Norvile Dean Stogdill Sr.", 5);
        Story("Creator of the first Mansion game", 5);
        Story("Dad you are missed", 5);
        WriteLine();
        Thread.Sleep(1000);
        Story("Thank you for playing", 5);
        Thread.Sleep(2000);
        WriteLine();
        WriteLine();
        Story("Press Space to Escape...", 5);
        while (ReadKey(true).Key != ConsoleKey.Spacebar) { }

        ExitGame();

        

    }

    // This section is for Class Blueprints

    class playerChar
    {
        public string Name = "";
        public string Archetype = "";
        public int Health;
        public string weaponType = "";
        public int minDmg;
        public int maxDmg;

        public double critChance;
        public double critMult =1;
        
    }

    class Warrior
    {
        public string Archetype = "Warrior";
        public int Health = 80;
        public string weaponType = "Great Sword";
        public int minDmg = 15;
        public int maxDmg = 45;
        public double critChance = 0.10;
        public double critMult = 1.1;

    }

    class Mage
    {
        public string Archetype = "Mage";
        public int Health = 60;
        public string weaponType = "Fireball";
        public int minDmg = 15;
        public int maxDmg = 50;
        public double critChance = 0.15;
        public double critMult = 3.00;
    }

    class Rogue
    {
        public string Archetype = "Rogue";
        public int Health = 70;
        public string weaponType = "Dual Daggers";
        public int minDmg = 15;
        public int maxDmg = 30;
        public double critChance = 0.30;
        public double critMult = 2.5;
    }
    class Skeleton
    {
        public string Name = "Skeleton";
        public int Health = 30;
        public int minDmg = 10;
        public int maxDmg = 25;
    }

    class Goblin
    {
        public string Name = "Goblin";
        public int Health = 40;
        public int minDmg = 15;
        public int maxDmg = 30;
    }

    class Gargoyle
    {
        public string Name = "Gargoyle";
        public int Health = 50;
        public int minDmg = 20;
        public int maxDmg = 35;
    }

    class SkeletonKing
    {
        public string Name = "Skeleton King";
        public int Health = 80;
        public string weaponType = "Cursed Sword ";
        public int minDmg = 5;
        public int maxDmg = 35;
    }



    

