using Formula1.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Formula1.Data;

public static class Formula1Seed
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Team>().HasData(
            new Team { Id=1, Name="Mercedes", FullName="Mercedes-AMG Petronas F1 Team", BaseCountry="Великобритания", TeamPrincipal="Toto Wolff", EngineSupplier="Mercedes", FirstSeason=1954, ConstructorsTitles=8, IsCurrent=true, ColorHex="#00A19C" },
            new Team { Id=2, Name="Ferrari", FullName="Scuderia Ferrari HP", BaseCountry="Италия", TeamPrincipal="Fred Vasseur", EngineSupplier="Ferrari", FirstSeason=1950, ConstructorsTitles=16, IsCurrent=true, ColorHex="#E80020" },
            new Team { Id=3, Name="McLaren", FullName="McLaren Formula 1 Team", BaseCountry="Великобритания", TeamPrincipal="Andrea Stella", EngineSupplier="Mercedes", FirstSeason=1966, ConstructorsTitles=9, IsCurrent=true, ColorHex="#FF8000" },
            new Team { Id=4, Name="Red Bull Racing", FullName="Oracle Red Bull Racing", BaseCountry="Великобритания", TeamPrincipal="Laurent Mekies", EngineSupplier="Red Bull Ford Powertrains", FirstSeason=2005, ConstructorsTitles=6, IsCurrent=true, ColorHex="#3671C6" },
            new Team { Id=5, Name="Alpine", FullName="BWT Alpine F1 Team", BaseCountry="Великобритания", TeamPrincipal="Flavio Briatore", EngineSupplier="Mercedes", FirstSeason=1986, ConstructorsTitles=2, IsCurrent=true, ColorHex="#2293D1" },
            new Team { Id=6, Name="Racing Bulls", FullName="Visa Cash App Racing Bulls F1 Team", BaseCountry="Италия", TeamPrincipal="Alan Permane", EngineSupplier="Red Bull Ford Powertrains", FirstSeason=1985, ConstructorsTitles=0, IsCurrent=true, ColorHex="#6692FF" },
            new Team { Id=7, Name="Haas", FullName="TGR Haas F1 Team", BaseCountry="САЩ", TeamPrincipal="Ayao Komatsu", EngineSupplier="Ferrari", FirstSeason=2016, ConstructorsTitles=0, IsCurrent=true, ColorHex="#B6BABD" },
            new Team { Id=8, Name="Williams", FullName="Atlassian Williams F1 Team", BaseCountry="Великобритания", TeamPrincipal="James Vowles", EngineSupplier="Mercedes", FirstSeason=1977, ConstructorsTitles=9, IsCurrent=true, ColorHex="#64C4FF" },
            new Team { Id=9, Name="Audi", FullName="Audi Revolut F1 Team", BaseCountry="Швейцария", TeamPrincipal="Jonathan Wheatley", EngineSupplier="Audi", FirstSeason=2026, ConstructorsTitles=0, IsCurrent=true, ColorHex="#FF2D00" },
            new Team { Id=10, Name="Aston Martin", FullName="Aston Martin Aramco F1 Team", BaseCountry="Великобритания", TeamPrincipal="Andy Cowell", EngineSupplier="Honda", FirstSeason=2021, ConstructorsTitles=0, IsCurrent=true, ColorHex="#229971" },
            new Team { Id=11, Name="Cadillac", FullName="Cadillac Formula 1 Team", BaseCountry="САЩ", TeamPrincipal="Graeme Lowdon", EngineSupplier="Ferrari", FirstSeason=2026, ConstructorsTitles=0, IsCurrent=true, ColorHex="#C8C8C8" },
            new Team { Id=12, Name="Lotus", FullName="Team Lotus", BaseCountry="Великобритания", TeamPrincipal="Colin Chapman", EngineSupplier="Ford", FirstSeason=1958, ConstructorsTitles=7, IsCurrent=false, ColorHex="#006F3C" }
        );

        var drivers = new List<Driver>
        {
            D(1,"George","Russell","Британска","1998-02-15","King's Lynn, Великобритания",63,0,3,25,"Пилот на Mercedes и победител в няколко Гран при.","Преди F1 печели последователно GP3 и Formula 2.",true,1),
            D(2,"Kimi","Antonelli","Италианска","2006-08-25","Болоня, Италия",12,0,3,12,"Млад италиански талант на Mercedes.","Дебютира във F1 преди да навърши 19 години.",true,1),
            D(3,"Charles","Leclerc","Монегаска","1997-10-16","Монте Карло, Монако",16,0,8,46,"Пилот на Ferrari, известен с високата си скорост в квалификациите.","Печели Formula 2 още в дебютния си сезон.",true,2),
            D(4,"Lewis","Hamilton","Британска","1985-01-07","Стивънидж, Великобритания",44,7,105,202,"Седемкратен световен шампион и един от най-успешните пилоти в историята.","Споделя рекорда от седем титли с Михаел Шумахер.",true,2),
            D(5,"Lando","Norris","Британска","1999-11-13","Бристол, Великобритания",4,0,8,40,"Пилот на McLaren с прецизен стил и силно състезателно темпо.","Започва състезателната си кариера в картинг на седем години.",true,3),
            D(6,"Oscar","Piastri","Австралийска","2001-04-06","Мелбърн, Австралия",81,0,9,30,"Пилот на McLaren и шампион във Formula 2 и Formula 3.","Печели F3 и F2 в последователни сезони.",true,3),
            D(7,"Max","Verstappen","Нидерландска","1997-09-30","Хаселт, Белгия",1,4,66,120,"Многократен световен шампион на Red Bull Racing.","Става най-младият победител във F1 на 18 години.",true,4),
            D(8,"Isack","Hadjar","Френска","2004-09-28","Париж, Франция",6,0,0,1,"Френско-алжирски пилот, израснал в програмата на Red Bull.","Прякорът му в младежките серии е Le Petit Prost.",true,4),
            D(9,"Pierre","Gasly","Френска","1996-02-07","Руан, Франция",10,0,1,5,"Победител в Гран при на Италия 2020.","Победата му в Монца е първата френска победа от 1996 г.",true,5),
            D(10,"Franco","Colapinto","Аржентинска","2003-05-27","Пилар, Аржентина",43,0,0,0,"Първият аржентински титулярен пилот във F1 от десетилетия.","Дебютът му възражда големия интерес към F1 в Аржентина.",true,5),
            D(11,"Liam","Lawson","Новозеландска","2002-02-11","Хейстингс, Нова Зеландия",30,0,0,0,"Новозеландски пилот от академията на Red Bull.","Печели състезание в DTM още като дебютант.",true,6),
            D(12,"Arvid","Lindblad","Британска","2007-08-08","Лондон, Великобритания",41,0,0,0,"Млад британски пилот, преминал през академията на Red Bull.","Получава специално разрешение за суперлиценз заради възрастта си.",true,6),
            D(13,"Esteban","Ocon","Френска","1996-09-17","Еврьо, Франция",31,0,1,4,"Френски пилот и победител в Гран при на Унгария 2021.","Семейството му продава дома си, за да финансира ранната му кариера.",true,7),
            D(14,"Oliver","Bearman","Британска","2005-05-08","Челмсфорд, Великобритания",87,0,0,0,"Британски пилот и възпитаник на академията на Ferrari.","Печели точки още при внезапния си дебют за Ferrari.",true,7),
            D(15,"Carlos","Sainz","Испанска","1994-09-01","Мадрид, Испания",55,0,4,28,"Испански победител в Гран при и пилот на Williams.","Син е на двукратния световен рали шампион Карлос Сайнц-старши.",true,8),
            D(16,"Alexander","Albon","Тайландска","1996-03-23","Лондон, Великобритания",23,0,0,2,"Тайландски пилот, известен с умението да пази гумите.","Състезава се под флага на Тайланд, родината на майка си.",true,8),
            D(17,"Nico","Hulkenberg","Германска","1987-08-19","Емерих, Германия",27,0,0,1,"Опитен германски пилот с победа в 24 часа на Льо Ман.","Печели Льо Ман 2015 при първото си участие.",true,9),
            D(18,"Gabriel","Bortoleto","Бразилска","2004-10-14","Сао Пауло, Бразилия",5,0,0,0,"Бразилски пилот, шампион във Formula 3 и Formula 2.","Печели F3 и F2 в поредни дебютни сезони.",true,9),
            D(19,"Fernando","Alonso","Испанска","1981-07-29","Овиедо, Испания",14,2,32,106,"Двукратен световен шампион и един от най-опитните пилоти.","Печели и 24 часа на Льо Ман два пъти.",true,10),
            D(20,"Lance","Stroll","Канадска","1998-10-29","Монреал, Канада",18,0,0,3,"Канадски пилот на Aston Martin.","Става най-младият новобранец на подиума при дебютния си сезон.",true,10),
            D(21,"Sergio","Perez","Мексиканска","1990-01-26","Гуадалахара, Мексико",11,0,6,39,"Мексикански победител в Гран при и пилот на Cadillac.","Първата му победа идва след 190 старта във F1.",true,11),
            D(22,"Valtteri","Bottas","Финландска","1989-08-28","Настола, Финландия",77,0,10,67,"Финландски победител в Гран при и пилот на Cadillac.","Поставя неофициален рекорд за скорост във F1 от над 370 km/h.",true,11),
            D(23,"Michael","Schumacher","Германска","1969-01-03","Хюрт, Германия",7,7,91,155,"Седемкратен световен шампион и символ на ерата на Ferrari.","Печели пет поредни титли между 2000 и 2004 г.",false,2),
            D(24,"Ayrton","Senna","Бразилска","1960-03-21","Сао Пауло, Бразилия",12,3,41,80,"Трикратен шампион, считан за един от най-великите квалификационни пилоти.","Победата му в Донингтън 1993 остава образец за каране на мокро.",false,3),
            D(25,"Alain","Prost","Френска","1955-02-24","Лорет, Франция",2,4,51,106,"Четирикратен шампион, наричан Професора.","Печели титлите си с три различни отбора.",false,3),
            D(26,"Juan Manuel","Fangio","Аржентинска","1911-06-24","Балкарсе, Аржентина",1,5,24,35,"Петкратен шампион от първото десетилетие на F1.","Печели титли с четири различни конструктора.",false,1),
            D(27,"Niki","Lauda","Австрийска","1949-02-22","Виена, Австрия",1,3,25,54,"Трикратен шампион и ключова фигура в безопасността и управлението на отбори.","Връща се към състезанията само шест седмици след тежката катастрофа през 1976 г.",false,2),
            D(28,"Sebastian","Vettel","Германска","1987-07-03","Хепенхайм, Германия",5,4,53,122,"Четирикратен световен шампион с Red Bull Racing.","Става най-младият световен шампион през 2010 г.",false,4),
            D(29,"Jim","Clark","Британска","1936-03-04","Килмани, Шотландия",4,2,25,32,"Двукратен шампион и един от най-естествено талантливите пилоти.","Печели Indianapolis 500 през 1965 г.",false,12),
            D(30,"Emerson","Fittipaldi","Бразилска","1946-12-12","Сао Пауло, Бразилия",5,2,14,35,"Първият бразилски световен шампион.","По-късно печели два пъти Indianapolis 500.",false,3)
        };
        modelBuilder.Entity<Driver>().HasData(drivers);

        modelBuilder.Entity<Circuit>().HasData(Circuits());
        modelBuilder.Entity<HistoricalEvent>().HasData(History());
    }

    private static Driver D(int id,string first,string last,string nationality,string birth,string place,int number,int titles,int wins,int podiums,string bio,string fact,bool current,int teamId) =>
        new() { Id=id, FirstName=first, LastName=last, Nationality=nationality, DateOfBirth=DateTime.Parse(birth), BirthPlace=place, CarNumber=number, Championships=titles, Wins=wins, Podiums=podiums, Biography=bio, InterestingFact=fact, IsCurrent=current, TeamId=teamId };

    private static Circuit C(int id,string name,string country,string city,double length,int laps,int first,string record,string holder,string fact,bool current,string years,string path) =>
        new() { Id=id, Name=name, Country=country, City=city, LengthKm=length, Laps=laps, FirstGrandPrixYear=first, LapRecord=record, LapRecordHolder=holder, InterestingFact=fact, IsCurrent=current, CalendarYears=years, LayoutPath=path };

    private static IEnumerable<Circuit> Circuits() => new[]
    {
        C(1,"Albert Park Grand Prix Circuit","Австралия","Мелбърн",5.278,58,1996,"1:19.813","Charles Leclerc","Полупостоянно трасе около езерото в Albert Park.",true,"1996-2019, 2022-2026","M20,70 C35,25 90,20 130,45 S215,95 250,45 L285,80 250,125 170,115 95,135 40,115 Z"),
        C(2,"Shanghai International Circuit","Китай","Шанхай",5.451,56,2004,"1:32.238","Michael Schumacher","Първите завои наподобяват китайския знак shang.",true,"2004-2019, 2024-2026","M25,80 C25,30 95,15 115,60 C140,120 210,125 250,85 L285,45 265,120 180,140 95,120 Z"),
        C(3,"Suzuka Circuit","Япония","Сузука",5.807,53,1987,"1:30.983","Lewis Hamilton","Единствената класическа писта във форма на осмица.",true,"1987-2006, 2009-2026","M20,95 C70,25 120,25 150,80 L210,25 285,55 235,105 165,70 105,135 35,120 Z"),
        C(4,"Miami International Autodrome","САЩ","Маями",5.412,57,2022,"1:29.708","Max Verstappen","Временно трасе около Hard Rock Stadium.",true,"2022-2026","M25,45 L110,25 180,55 275,35 245,95 175,135 105,105 35,125 Z"),
        C(5,"Circuit Gilles-Villeneuve","Канада","Монреал",4.361,70,1978,"1:13.078","Valtteri Bottas","Стената на шампионите е сред най-известните места във F1.",true,"1978-2026","M35,30 L270,30 285,60 245,85 280,115 45,130 20,95 60,70 Z"),
        C(6,"Circuit de Monaco","Монако","Монте Карло",3.337,78,1950,"1:12.909","Lewis Hamilton","Най-късото и тясно трасе в календара.",true,"1950, 1955-2026","M25,110 L60,35 135,25 170,60 255,35 285,80 230,125 145,110 85,135 Z"),
        C(7,"Circuit de Barcelona-Catalunya","Испания","Монмело",4.657,66,1991,"1:16.330","Max Verstappen","Дълги години е основна тестова писта заради разнообразните завои.",true,"1991-2026","M25,45 L120,25 170,55 275,45 250,110 180,130 120,95 45,125 Z"),
        C(8,"Red Bull Ring","Австрия","Шпилберг",4.318,71,1970,"1:05.619","Carlos Sainz","Къса писта с голяма денивелация и бързи обиколки.",true,"1970-1987, 1997-2003, 2014-2026","M30,120 L55,45 145,25 265,50 235,105 150,130 80,95 Z"),
        C(9,"Silverstone Circuit","Великобритания","Силвърстоун",5.891,52,1950,"1:27.097","Max Verstappen","Домакин е на първото състезание от световния шампионат през 1950 г.",true,"1950-2026","M25,75 L75,25 145,45 210,20 285,65 245,125 170,105 95,135 40,110 Z"),
        C(10,"Circuit de Spa-Francorchamps","Белгия","Спа",7.004,44,1950,"1:44.701","Sergio Perez","Най-дългата писта в календара и дом на Eau Rouge/Raidillon.",true,"1950-1970, 1983-2026","M25,100 L65,25 135,55 205,20 285,60 260,120 185,135 115,100 50,135 Z"),
        C(11,"Hungaroring","Унгария","Модьород",4.381,70,1986,"1:16.627","Lewis Hamilton","Тясното и технично трасе често е сравнявано с картинг писта.",true,"1986-2026","M25,65 C65,15 135,30 150,75 S235,135 280,80 L245,35 175,110 85,130 35,105 Z"),
        C(12,"Circuit Zandvoort","Нидерландия","Зандворт",4.259,72,1952,"1:11.097","Lewis Hamilton","Завоите Hugenholtz и Arie Luyendyk са силно наклонени.",true,"1952-1985, 2021-2026","M25,100 C50,25 120,20 160,65 C200,120 255,120 280,65 L245,30 175,105 95,135 Z"),
        C(13,"Autodromo Nazionale Monza","Италия","Монца",5.793,53,1950,"1:21.046","Rubens Barrichello","Храмът на скоростта е най-бързата класическа писта.",true,"1950-2026","M25,45 L275,45 250,80 280,115 80,130 35,100 65,70 Z"),
        C(14,"Madring","Испания","Мадрид",5.474,57,2026,"Няма","Няма","Ново хибридно градско трасе около IFEMA Madrid.",true,"2026-","M25,75 L80,30 145,55 210,25 285,60 245,110 180,135 105,95 45,125 Z"),
        C(15,"Baku City Circuit","Азербайджан","Баку",6.003,51,2016,"1:43.009","Charles Leclerc","Комбинира тесния стар град с над 2 km пълна газ.",true,"2016-2026","M25,125 L25,35 110,35 110,70 165,70 165,25 285,25 260,125 180,105 90,135 Z"),
        C(16,"Marina Bay Street Circuit","Сингапур","Сингапур",4.940,62,2008,"1:35.867","Lewis Hamilton","Първото нощно състезание в историята на F1.",true,"2008-2026","M25,30 L95,30 95,60 155,60 155,25 275,25 275,90 225,90 225,130 110,130 110,95 35,95 Z"),
        C(17,"Circuit of the Americas","САЩ","Остин",5.513,56,2012,"1:36.169","Charles Leclerc","Първият завой се изкачва стръмно към сляп апекс.",true,"2012-2026","M25,120 L55,25 115,45 170,20 285,55 250,105 190,130 125,90 45,135 Z"),
        C(18,"Autodromo Hermanos Rodriguez","Мексико","Мексико Сити",4.304,71,1963,"1:17.774","Valtteri Bottas","Намира се на над 2200 m надморска височина.",true,"1963-1970, 1986-1992, 2015-2026","M25,40 L275,40 260,75 285,105 190,130 135,100 80,130 35,95 65,65 Z"),
        C(19,"Autodromo Jose Carlos Pace","Бразилия","Сао Пауло",4.309,71,1973,"1:10.540","Valtteri Bottas","Интерлагос се кара обратно на часовниковата стрелка.",true,"1973-1977, 1979-1980, 1990-2026","M25,105 C50,30 120,20 155,70 C190,120 250,135 285,75 L245,35 170,105 90,130 Z"),
        C(20,"Las Vegas Strip Circuit","САЩ","Лас Вегас",6.201,50,2023,"1:34.876","Lando Norris","Дългата права преминава по прочутия Las Vegas Strip.",true,"2023-2026","M25,30 L275,30 275,70 225,70 225,120 75,120 75,85 25,85 Z"),
        C(21,"Lusail International Circuit","Катар","Лусаил",5.419,57,2021,"1:22.384","Lando Norris","Бързо и плавно трасе, първоначално построено за мотоциклети.",true,"2021, 2023-2026","M25,80 C40,25 110,20 150,55 S230,130 285,75 L250,30 175,105 95,135 40,115 Z"),
        C(22,"Yas Marina Circuit","ОАЕ","Абу Даби",5.281,58,2009,"1:26.103","Max Verstappen","Сезонът традиционно завършва под залязващото слънце.",true,"2009-2026","M25,40 L110,25 145,70 225,30 285,65 250,125 150,110 80,135 35,95 Z"),
        C(23,"Nurburgring","Германия","Нюрбург",5.148,60,1951,"1:28.139","Max Verstappen","Историческият Nordschleife е дълъг над 20 km.",false,"1951-1976, периодично до 2020","M25,95 C55,15 125,25 150,70 S235,130 285,65 L250,25 175,110 95,135 Z"),
        C(24,"Hockenheimring","Германия","Хокенхайм",4.574,67,1970,"1:13.780","Kimi Raikkonen","Старото трасе преминава през гората с много дълги прави.",false,"1970-2019, с прекъсвания","M25,35 L275,35 250,70 280,110 180,135 115,95 45,125 Z"),
        C(25,"Sepang International Circuit","Малайзия","Сепанг",5.543,56,1999,"1:34.080","Sebastian Vettel","Широката писта е известна с тропически бури.",false,"1999-2017","M25,75 C55,20 120,25 155,70 L225,25 285,70 245,125 160,105 85,135 Z"),
        C(26,"Istanbul Park","Турция","Истанбул",5.338,58,2005,"1:24.770","Juan Pablo Montoya","Завой 8 има няколко апекса и огромно странично натоварване.",false,"2005-2011, 2020-2021","M25,110 L60,35 125,25 155,75 215,30 285,65 245,125 170,105 95,135 Z"),
        C(27,"Kyalami Grand Prix Circuit","Южна Африка","Мидранд",4.261,72,1967,"1:17.578","Nigel Mansell","Една от най-значимите африкански писти в историята на F1.",false,"1967-1985, 1992-1993","M25,105 C50,25 125,20 160,70 S240,130 285,70 L245,30 170,105 90,135 Z"),
        C(28,"Indianapolis Motor Speedway","САЩ","Индианаполис",4.192,73,1950,"1:10.399","Rubens Barrichello","F1 използва част от овала и вътрешна секция.",false,"1950-1960, 2000-2007","M25,30 L275,30 275,120 25,120 Z M75,75 C120,40 180,40 230,80"),
        C(29,"Buenos Aires Circuit","Аржентина","Буенос Айрес",4.259,72,1953,"1:27.981","Gerhard Berger","Пистата използва различни конфигурации през отделните епохи.",false,"1953-1998, с прекъсвания","M25,80 C55,20 125,30 160,75 L230,25 285,80 245,125 165,105 90,135 Z"),
        C(30,"Adelaide Street Circuit","Австралия","Аделаида",3.780,81,1985,"1:15.381","Damon Hill","Бивш финал на сезона с прочутия завой Brewery Bend.",false,"1985-1995","M25,30 L190,30 190,60 275,60 275,120 100,120 100,90 25,90 Z")
    };

    private static IEnumerable<HistoricalEvent> History() => new[]
    {
        new HistoricalEvent { Id=1, Year=1950, Title="Начало на световния шампионат", Description="На 13 май 1950 г. в Силвърстоун се провежда първото състезание от световния шампионат на пилотите.", Category="Основаване", KeyPerson="Giuseppe Farina", Location="Силвърстоун", Impact="Създава се официалната структура на съвременната Formula 1." },
        new HistoricalEvent { Id=2, Year=1958, Title="Титла при конструкторите", Description="Въвежда се отделен шампионат за конструкторите, спечелен първо от Vanwall.", Category="Регламент", KeyPerson="Tony Vandervell", Location="Европа", Impact="Отборната инженерна работа получава собствено световно отличие." },
        new HistoricalEvent { Id=3, Year=1968, Title="Поява на аеродинамичните крила", Description="Отборите започват да използват крила за притискане и скорост в завоите.", Category="Технология", KeyPerson="Colin Chapman", Location="Монако", Impact="Аеродинамиката се превръща в ключов фактор за представянето." },
        new HistoricalEvent { Id=4, Year=1977, Title="Турбо ерата започва", Description="Renault дебютира с турбокомпресорен двигател, който по-късно променя спорта.", Category="Двигатели", KeyPerson="Jean-Pierre Jabouille", Location="Силвърстоун", Impact="Мощността достига невиждани нива през 80-те години." },
        new HistoricalEvent { Id=5, Year=1981, Title="Първото споразумение Concorde", Description="Отборите, FIA и търговските права договарят управлението и приходите на шампионата.", Category="Управление", KeyPerson="Bernie Ecclestone", Location="Париж", Impact="Поставя основите на професионалната и търговска структура на F1." },
        new HistoricalEvent { Id=6, Year=1994, Title="Нова ера на безопасността", Description="След трагичния уикенд в Имола правилата, пистите и защитата на пилотите се променят ускорено.", Category="Безопасност", KeyPerson="Ayrton Senna", Location="Имола", Impact="Създават се системни мерки, които значително намаляват риска." },
        new HistoricalEvent { Id=7, Year=2009, Title="KERS и възстановяване на енергия", Description="Въвежда се система за съхраняване на енергията при спиране и кратко допълнително ускорение.", Category="Хибридни системи", KeyPerson="Инженерните екипи", Location="Световен шампионат", Impact="Подготвя прехода към по-сложни хибридни задвижвания." },
        new HistoricalEvent { Id=8, Year=2014, Title="Хибридни турбо двигатели", Description="1.6-литровите V6 турбо задвижвания комбинират двигател с вътрешно горене и електрически системи.", Category="Двигатели", KeyPerson="Mercedes High Performance Powertrains", Location="Световен шампионат", Impact="Ефективността и управлението на енергията стават решаващи." },
        new HistoricalEvent { Id=9, Year=2018, Title="Halo става задължителен", Description="Защитната конструкция около кокпита е въведена за всички автомобили.", Category="Безопасност", KeyPerson="FIA", Location="Световен шампионат", Impact="Halo доказва способността си да предотвратява тежки травми." },
        new HistoricalEvent { Id=10, Year=2022, Title="Завръщане на ground effect", Description="Новите правила преместват голяма част от притискането под пода на автомобила.", Category="Аеродинамика", KeyPerson="FIA Technical Department", Location="Световен шампионат", Impact="Целта е по-близко следване и повече борба на пистата." },
        new HistoricalEvent { Id=11, Year=2026, Title="Ново поколение автомобили", Description="По-малки автомобили, активна аеродинамика и ново съотношение между електрическа и термична мощност.", Category="Регламент", KeyPerson="FIA и производителите", Location="Световен шампионат", Impact="Фокус върху устойчиви горива, ефективност и нови производители." }
    };
}
