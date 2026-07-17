using Newtonsoft.Json;
using JsonSerializer = Newtonsoft.Json.JsonSerializer;


namespace ConsoleApp1 {

    class Notification {
        private string title;
        private string topic;
        private DateTime dateTime;

        public Notification(string title, string topic) {
            Title = title;
            Topic = topic;
            DateTime = DateTime.Now;
        }

        public string Title {
            get { return title; }
            set {
                if (value.Length > 0)
                    title = value;
                else
                    throw new Exception("Invalid title...");
            }
        }

        public string Topic {
            get { return topic; }
            set {
                if (value.Length > 0)
                    topic = value;
                else
                    throw new Exception("Invalid topic...");
            }
        }

        public DateTime DateTime {
            get { return dateTime; }
            set { dateTime = value; }
        }

        public override string ToString() {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Title: {Title}");
            Console.ResetColor();

            Console.WriteLine($"Topic: {Topic}");
            Console.WriteLine($"Date: {DateTime}");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("--------------------------------");
            Console.ResetColor();
            return null;
        }
    }
    class Language {
        private string name;
        private string level;

        public Language(string name, string level) {
            Name = name;
            Level = level;
        }

        public string Name {
            get { return name; }
            set {
                if (value.Length > 0) {
                    name = value;
                }
                else {
                    throw new Exception("Invalid language name error...");
                }
            }
        }

        public string Level {
            get { return level; }
            set {
                if (value.Length > 0) {
                    level = value;
                }
                else {
                    throw new Exception("Invalid language level error...");
                }
            }
        }
    }

    class CV {
        private string specialty;
        private string school;
        private int universityScore;
        private List<string> skills;
        private List<string> companies;
        private DateTime startDate;
        private DateTime endDate;
        private List<Language> languages;
        private bool hasHonoursDiploma;
        private string gitLink;
        private string linkedIn;

        public CV(string specialty, string school, int universityScore,
                  List<string> skills, List<string> companies,
                  DateTime startDate, DateTime endDate,
                  List<Language> languages, bool hasHonoursDiploma,
                  string gitLink, string linkedIn) {
            Specialty = specialty;
            School = school;
            UniversityScore = universityScore;
            Skills = skills;
            Companies = companies;
            StartDate = startDate;
            EndDate = endDate;
            Languages = languages;
            HasHonoursDiploma = hasHonoursDiploma;
            GitLink = gitLink;
            LinkedIn = linkedIn;
        }

        public string Specialty {
            get { return specialty; }
            set {
                if (value.Length > 0) {
                    specialty = value;
                }
                else {
                    throw new Exception("Invalid specialty error...");
                }
            }
        }

        public string School {
            get { return school; }
            set {
                if (value.Length > 0) {
                    school = value;
                }
                else {
                    throw new Exception("Invalid school error...");
                }
            }
        }

        public int UniversityScore {
            get { return universityScore; }
            set {
                if (value >= 0 && value <= 700) {
                    universityScore = value;
                }
                else {
                    throw new Exception("Invalid university score error...");
                }
            }
        }

        public List<string> Skills {
            get { return skills; }
            set {
                if (value != null) {
                    skills = value;
                }
                else {
                    throw new Exception("Invalid skills error...");
                }
            }
        }

        public List<string> Companies {
            get { return companies; }
            set {
                if (value != null) {
                    companies = value;
                }
                else {
                    throw new Exception("Invalid companies error..");
                }
            }
        }

        public DateTime StartDate {
            get { return startDate; }
            set { startDate = value; }
        }

        public DateTime EndDate {
            get { return endDate; }
            set {
                if (value >= StartDate) {
                    endDate = value;
                }
                else {
                    throw new Exception("End date cannot be earlier than start date!");
                }
            }
        }

        public List<Language> Languages {
            get { return languages; }
            set {
                if (value != null) {
                    languages = value;
                }
                else {
                    throw new Exception("Invalid languages error...");
                }
            }
        }

        public bool HasHonoursDiploma {
            get { return hasHonoursDiploma; }
            set { hasHonoursDiploma = value; }
        }

        public string GitLink {
            get { return gitLink; }
            set {
                if (value.Length > 0) {
                    gitLink = value;
                }
                else {
                    throw new Exception("Invalid Git link...");
                }
            }
        }

        public string LinkedIn {
            get { return linkedIn; }
            set {
                if (value.Length > 0) {
                    linkedIn = value;
                }
                else {
                    throw new Exception("Invalid LinkedIn link...");
                }
            }
        }

        public void ShowCV() {
            Console.WriteLine("~~~~~ CV ~~~~~");
            Console.WriteLine($"Specialty: {Specialty}");
            Console.WriteLine($"School: {School}");
            Console.WriteLine($"University Score: {UniversityScore}");

            Console.Write("Skills: ");
            foreach (var skill in Skills) {
                Console.Write(skill + " ");
            }
            Console.WriteLine();

            Console.Write("Companies: ");
            foreach (var company in Companies) {
                Console.Write(company + " ");
            }
            Console.WriteLine();

            Console.WriteLine($"Start Date: {StartDate.ToShortDateString()}");
            Console.WriteLine($"End Date: {EndDate.ToShortDateString()}");

            Console.Write("Languages: ");
            foreach (var language in Languages) {
                Console.Write($"{language.Name}({language.Level}) ");
            }
            Console.WriteLine();

            Console.WriteLine($"Has Honours Diploma: {HasHonoursDiploma}");
            Console.WriteLine($"Git Link: {GitLink}");
            Console.WriteLine($"LinkedIn: {LinkedIn}");
        }
    }

    class Vacancy {
        private string title;
        private string city;
        private double salary;
        private string description;
        private int experience;

        public Vacancy(string title, string city, double salary, int experience, string description) {
            Title = title;
            City = city;
            Salary = salary;
            Experience = experience;
            Description = description;
        }

        public string Description {
            get { return description; }
            set {
                if (value.Length > 0) {
                    description = value;
                }
                else {
                    throw new Exception("Invalid description error...");
                }
            }
        }
        public string Title {
            get { return title; }
            set {
                if (value.Length > 0) {
                    title = value;
                }
                else {
                    throw new Exception("Invalid title error...");
                }
            }
        }

        public string City {
            get { return city; }
            set {
                if (value.Length > 0) {
                    city = value;
                }
                else {
                    throw new Exception("Invalid city error...");
                }
            }
        }

        public double Salary {
            get { return salary; }
            set {
                if (value > 0) {
                    salary = value;
                }
                else {
                    throw new Exception("Invalid salary error...");
                }
            }
        }

        public int Experience {
            get { return experience; }
            set {
                if (value >= 0) {
                    experience = value;
                }
                else {
                    throw new Exception("Invalid experience error...");
                }
            }
        }

        public override string ToString() {
            return $"Title: {Title}\n" +
                   $"Description: {Description}\n" +
                   $"City: {City}\n" +
                   $"Salary: {Salary}\n" +
                   $"Experience: {Experience}" +
                   "\n___________________________________";
        }
    }

    class User {
        private string username;
        private string password;
        private int id;
        private string name;
        private string surname;
        private string city;
        private string phone;
        private int age;

        public User() {
            
        }
        public User(string username, string password, int id, string name, string surname, string city, string phone, int age) {
            Username = username;
            Password = password;
            ID = id;
            Name = name;
            Surname = surname;
            City = city;
            Phone = phone;
            Age = age;

        }
        public string Username {
            get { return username; }
            set {
                if (value.Length >= 4) {
                    username = value;
                }
                else {
                    throw new Exception("Username minimum 4 simvol olmalidir!");
                }
            }
        }

        public string Password {
            get { return password; }
            set {
                if (value.Length >= 8) {
                    password = value;
                }
                else {
                    throw new Exception("Password minimum 8 simvol olmalidir!");
                }
            }
        }
        public int ID {
            get { return id; }
            set {
                if (value > 0) {
                    id = value;
                }
                else {
                    throw new Exception("Invalid ID error...");
                }
            }
        }

        public string Name {
            get { return name; }
            set {
                if (value.Length >= 3) {
                    name = value;
                }
                else {
                    throw new Exception("Invalid name error...");
                }
            }
        }

        public string Surname {
            get { return surname; }
            set {
                if (value.Length > 0) {
                    surname = value;
                }
                else {
                    throw new Exception("Invalid surname error...");
                }
            }
        }

        public string City {
            get { return city; }
            set {
                if (value.Length > 0) {
                    city = value;
                }
                else {
                    throw new Exception("Invalid city error...");
                }
            }
        }

        public string Phone {
            get { return phone; }
            set {
                if (value.Length >= 10) {
                    phone = value;
                }
                else {
                    throw new Exception("Invalid phone error...");
                }
            }
        }

        public int Age {
            get { return age; }
            set {
                if (value >= 18 && value <= 100) {
                    age = value;
                }
                else {
                    throw new Exception("Invalid age error...");
                }
            }
        }




    }
    class Worker : User {
        private CV cv;
        public List<Notification> notification_box { get; set; } = new(); 
        public Worker() : base() {

        }
        
        public Worker(string username, string password, int id, string name, string surname, string city, string phone, int age, CV cv) : base(username, password, id, name, surname, city, phone, age) {
            CV = cv;
        }

        public CV CV {
            get { return cv; }
            set {
                if (value != null) {
                    cv = value;
                }
                else {
                    throw new Exception("Invalid CV error...");
                }
            }
        }

        public void ShowCv() {
            cv.ShowCV();
            Console.WriteLine("___________________________________");
        }


        public void ShowWorker() {
            Console.WriteLine($"ID: {ID}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Surname: {Surname}");
            Console.WriteLine($"City: {City}");
            Console.WriteLine($"Phone: {Phone}");
            Console.WriteLine($"Age: {Age}");
            cv.ShowCV();
            Console.WriteLine();
        }


        public void ShowNotificationBox() {
            if (notification_box.Count == 0) {
                Console.WriteLine("Notification box is empty");
            }
            foreach (var item in notification_box) {
                Console.WriteLine("_________________________________________________");
                Console.WriteLine(item);
                Console.WriteLine("_________________________________________________");
            }

        }

        public void AddToNotificationBox(Notification new_meassage) {
            notification_box.Add(new_meassage);
        }
    }

    class Employer : User {
        private List<Vacancy> vacancies = new List<Vacancy>();
        private string company;
        public List<Worker> notification_box = new List<Worker>();

        public Employer() : base() {

        }
        public Employer(string username, string password, int id, string name, string surname, string city, string phone, int age, string r_company) : base(username, password, id, name, surname, city, phone, age) {
            Company = r_company;
        }

        public string Company {
            get { return company; }
            set {
                if (value.Length > 0)
                    company = value;
                else
                    throw new Exception("Invalid company...");
            }
        }
        public List<Vacancy> Vacancies {
            get { return vacancies; }
            set {
                if (value != null) {
                    vacancies = value;
                }
                else {
                    throw new Exception("Invalid vacancies error...");
                }
            }
        }

        public void AddVacancy(Vacancy vacancy) {
            vacancies.Add(vacancy);
        }

        public void ShowVacancies() {
            if (Vacancies.Count == 0) {
                Console.WriteLine("There isn't any vacations");
                return;
            }
            for (int i = 0; i < vacancies.Count; i++) {
                if (i == vacancies.Count - 1) {
                    Console.WriteLine(vacancies[i]);
                    Console.WriteLine("Company:" + company);
                    Console.ForegroundColor = ConsoleColor.Yellow;

                    Console.ResetColor();
                    return;
                }
                Console.WriteLine(vacancies[i]);
            }
        }

        public void AddToBox(Worker worker) {
            foreach (var item in notification_box) {
                if (worker.Username == item.Username) {
                    Console.WriteLine("This username has been added");
                    return;
                }
            }
            notification_box.Add(worker);
        }

        public void Show_Box() {
            if (notification_box.Count == 0) {
                Console.WriteLine("Notification Box Is Empty");
                return;
            }
            int counter = 0;
            foreach (var item in notification_box) {
                counter++;
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("___________________________________");
                Console.ResetColor();
                Console.WriteLine($"Applied Worker {counter}");
                item.ShowWorker();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("___________________________________");
                Console.ResetColor();
            }
            Console.WriteLine();
        }

        public void Add_Application(Worker worker) {
            foreach (var item in notification_box) {
                if (worker.Username == item.Username) {
                    throw new Exception("Cv has been sent !");
                }
            }
            notification_box.Add(worker);
        }

        public Worker GetAnWorkerOption(int application_line) {
            if (application_line > notification_box.Count || application_line < 0) {
                throw new Exception("Invalid selection error");
                
            }
            return notification_box[application_line - 1];
        }
        public void Accept_Application(int application_line) {
            if (application_line <= 0 || application_line > notification_box.Count) {
                throw new Exception("Cv hasn't been founded");
            }
            notification_box.RemoveAt(application_line - 1);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Acceppted Succesfully,Worker will be Notify");
            Console.ResetColor();
        }


    }

    class Database {
        public List<Employer> Employers = new();
        public List<Worker> Workers = new();

        public void AddWorker(Worker worker) {
            Workers.Add(worker);
        }
        public void AddEmployer(Employer employer) {
            Employers.Add(employer);
        }

        public string SearchForSigning(string username, string password) {
            var employer = Employers.FirstOrDefault(usr => usr.Username == username && usr.Password == password);

            if (employer != null) {
                Console.WriteLine($"Welcome {employer.Name} {employer.Surname} !");
                return "Employer";
            }

            var worker = Workers.FirstOrDefault(usr => usr.Username == username && usr.Password == password);

            if (worker != null) {
                Console.WriteLine($"Welcome {worker.Name} {worker.Surname} !");
                return "Worker";
            }
            return "None";
        }

        public Employer GetEmployer(string username, string password) {
            var employer = Employers.FirstOrDefault(usr => usr.Username == username && usr.Password == password);
            return employer;
        }

        public Worker GetWorker(string username, string password) {
            var worker = Workers.FirstOrDefault(usr => usr.Username == username && usr.Password == password);
            return worker;
        }

        public void ShowAllVacancies() {
            int counter = 0;
            foreach (var item in Employers) {
                counter++;
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("___________________________________");
                Console.ResetColor();
                Console.WriteLine("Employer " + counter + ":");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("___________________________________");
                Console.ResetColor();
                item.ShowVacancies();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("___________________________________");
                Console.ResetColor();

            }

        }

        public string ShowAllFiltredVacancies(string filtered_category) {
            int counter = 0;
            bool l = false;
            foreach (var employer in Employers) {
                foreach (var vacancy in employer.Vacancies) {
                    if (vacancy.Title.ToLower() == filtered_category.ToLower()) {
                        l = true;
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("___________________________________");
                        counter++;
                        Console.WriteLine("Vacancy " + counter + ":");
                        Console.ResetColor();
                        Console.WriteLine(vacancy);
                        Console.WriteLine(employer.Company);
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("___________________________________");
                        Console.ResetColor();
                    }
                }
            }
            if (l == false) {
                Console.WriteLine("Result hasn't been found");
                return "no";
            }
            Console.WriteLine();
            return null;
        }

        public void ChooseVac(string filtered_category, int lineof_vacancy, Worker worker) {
            int counter = 0;
            foreach (var employer in Employers) {
                foreach (var vacancy in employer.Vacancies) {
                    if (vacancy.Title == filtered_category) {
                        if (counter == lineof_vacancy - 1) {
                            employer.AddToBox(worker);
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("\nApplied Succesfully !!!\n");
                            Console.ResetColor();
                            return;
                        }
                        counter++;
                    }
                }
            }
            throw new Exception("Invalid vacancy selection.");
        }

        public void AcceptApplication(string username, string password, int application_line) {
            var employer = Employers.FirstOrDefault(usr => usr.Username == username && usr.Password == password);
            employer.Accept_Application(application_line);
        }


        public void SendApplyingMessageToWorker(string username, string password, Notification notification, int application_line) {
            var employer = Employers.FirstOrDefault(usr => usr.Username == username && usr.Password == password);
            var worker_to_notify = employer.GetAnWorkerOption(application_line);
            worker_to_notify.AddToNotificationBox(notification);
        }

        public override string ToString() {
            Console.WriteLine("Employers:");

            foreach (var employer in Employers)
                Console.WriteLine(employer.Name);

            Console.WriteLine("Workers:");

            foreach (var worker in Workers)
                Console.WriteLine(worker.Name);

            return null;
        }
    }
    internal class Program {
        static void MyJsonSerializer(Database db) {
            var serializer = new JsonSerializer();
            using (var sw = new StreamWriter("DataBase.json")) {
                using (var jw = new JsonTextWriter(sw)) {
                    jw.Formatting = Newtonsoft.Json.Formatting.Indented;
                    serializer.Serialize(jw, db);
                }
            }
        }

        static Database MyJsonDeSerializer() {
            var serializer = new JsonSerializer();
            using (var sr = new StreamReader("DataBase.json")) {
                using (var jr = new JsonTextReader(sr)) {
                    return serializer.Deserialize<Database>(jr);
                }
            }
            
        }
        static void Main(string[] args) {
            Database database;

            if (File.Exists("DataBase.json")) {
                database = MyJsonDeSerializer();
            }
            else {
                database = new Database();

                #region Default_Values
                CV worker1_cv = new CV(
                "Frontender",
                "279",
                577,
                new List<string> { "HTML", "CSS", "JavaScript", "React" },
                new List<string> { "ABC Company", "XYZ Company" },
                new DateTime(2023, 1, 1),
                new DateTime(2025, 1, 1),
                new List<Language>{
                        new Language("English", "B2"),
                        new Language("Turkish", "C1")
                },
                true,
                "https://github.com/worker1",
                "https://linkedin.com/in/worker1"
                );
                Worker worker_1 = new Worker(
                    "valiyev_787",
                    "1903_messi",
                    171,
                    "Saleh",
                    "Valiyev",
                    "Baki",
                    "0558711719",
                    25,
                    worker1_cv
                );

                CV worker2_cv = new CV(
                    "Backender",
                    "Kaspi Liseyi",
                    636,
                    new List<string> { "Python", "C#", "C++", "SQL" },
                    new List<string> { "InLab", "Prosol" },
                    new DateTime(2020, 3, 9),
                    new DateTime(2025, 11, 5),
                    new List<Language>{
                    new Language("English", "B2"),
                    new Language("Russian", "B2")
                    },
                    true,
                    "https://github.com/worker2",
                    "https://linkedin.com/in/worker2"
                );
                Worker worker_2 = new Worker(
                    "sadiqLMNR",
                    "sadiq_5555",
                    100,
                    "Sadiq",
                    "Abdullayev",
                    "Baki",
                    "0776557755",
                    29,
                    worker2_cv
                );

                database.AddWorker(worker_1);
                database.AddWorker(worker_2);


                //////////////////////////// DEFAULT VACANCIES AND EMPLOYERS             

                Vacancy vacancy1 = new Vacancy(
                    "Backender",
                    "Baku",
                    2500,
                    2,
                    "C# Developer"
                );

                Vacancy vacancy2 = new Vacancy(
                    "Frontender",
                    "Baku",
                    1800,
                    2,
                    "HTMl/CSS,React,Js Developer"
                );

                Vacancy vacancy3 = new Vacancy(
                    "Backender",
                    "Sumqayit",
                    2200,
                    3,
                    "Java,Node Js Developer"
                );

                Vacancy vacancy4 = new Vacancy(
                    "Designer",
                    "Baku",
                    1700,
                    1,
                    "Figma, UI Design, UX Design"
                );

                Employer employer1 = new Employer(
                    "ali_emp",
                    "Ali12345",
                    1,
                    "Ali",
                    "Memmedov",
                    "Baku",
                    "0501234567",
                    30,
                    "Baku Electronics"
                );



                Employer employer2 = new Employer(
                    "leyla_emp",
                    "Leyla123",
                    2,
                    "Leyla",
                    "Hesenova",
                    "Ganja",
                    "0559876543",
                    28,
                    "ABB"
                );

                employer1.AddVacancy(vacancy1);
                employer1.AddVacancy(vacancy2);

                employer2.AddVacancy(vacancy3);
                employer2.AddVacancy(vacancy4);

                database.AddEmployer(employer1);
                database.AddEmployer(employer2);
                #endregion

                MyJsonSerializer(database);
            }



            MyJsonSerializer(database);

            while (true) {
                try {
                    Console.Write("Click '0' for stoping code,Click any button for going:");
                    string answerfrom_user = Console.ReadLine();

                    if (answerfrom_user == "0") {
                        break;
                    }
                    Console.Write("\nEnter your username:");
                    string username = Console.ReadLine();
                    Console.Write("Enter your password:");
                    string password = Console.ReadLine();


                    var user_check = database.SearchForSigning(username, password);

                    if (user_check == "Worker") {
                        while (true) {
                            Console.WriteLine("\n<<<<< Worker Menu >>>>>");
                            Console.WriteLine("1. Show All Vacancies");
                            Console.WriteLine("2. Show Vacancy By Filtering");
                            Console.WriteLine("3. Apply Vacancy");
                            Console.WriteLine("4. Notifications");
                            Console.WriteLine("5. Show My CV");
                            Console.WriteLine("6. Exit");

                            Console.Write("Choose: ");
                            int choice = Convert.ToInt32(Console.ReadLine());

                            if (choice == 1) {
                                database.ShowAllVacancies();
                            }
                            else if (choice == 2) {
                                Console.WriteLine("\nFilter Sections:");
                                Console.WriteLine("1-Frontender");
                                Console.WriteLine("2-Backender");
                                Console.WriteLine("3-UI/UX Designer");
                                Console.Write("(Choosing By Number)\nChoose:");

                                int filter_choice = Convert.ToInt32(Console.ReadLine());
                                Console.WriteLine();

                                if (filter_choice == 1) {
                                    database.ShowAllFiltredVacancies("Frontender");
                                }
                                else if (filter_choice == 2) {
                                    database.ShowAllFiltredVacancies("Backender");
                                }
                                else if (filter_choice == 3) {
                                    database.ShowAllFiltredVacancies("Designer");
                                }

                                else {
                                    Console.WriteLine("Invalid choice!");
                                }

                            }
                            else if (choice == 3) {
                                Console.WriteLine("\nFilter Sections:");
                                Console.WriteLine("1-Frontender");
                                Console.WriteLine("2-Backender");
                                Console.WriteLine("3-UI/UX Designer");
                                Console.Write("(Choosing By Number)\nChoose:");

                                int filter_choice = Convert.ToInt32(Console.ReadLine());
                                Console.WriteLine();

                                if (filter_choice == 1) {
                                    if (database.ShowAllFiltredVacancies("Frontender") == "no") {
                                        continue;
                                    }
                                    else {
                                        Console.Write("Choose vacancy(Choosing By Number)\nChoose:");
                                        int vac_choice = Convert.ToInt32(Console.ReadLine());
                                        database.ChooseVac("Frontender", vac_choice, database.GetWorker(username, password));
                                        MyJsonSerializer(database);

                                    }

                                }
                                else if (filter_choice == 2) {
                                    if (database.ShowAllFiltredVacancies("Backender") == "no") {
                                        continue;
                                    }
                                    else {
                                        Console.Write("Choose vacancy(Choosing By Number)\nChoose:");
                                        int vac_choice = Convert.ToInt32(Console.ReadLine());
                                        database.ChooseVac("Backender", vac_choice, database.GetWorker(username, password));
                                    }
                                }
                                else if (filter_choice == 3) {
                                    if (database.ShowAllFiltredVacancies("Designer") == "no") {
                                        continue;
                                    }
                                    else {
                                        Console.Write("Choose vacancy(Choosing By Number)\nChoose:");
                                        int vac_choice = Convert.ToInt32(Console.ReadLine());
                                        database.ChooseVac("Designer", vac_choice, database.GetWorker(username, password));

                                    }
                                }

                                else {
                                    Console.WriteLine("Invalid choice!");
                                }
                            }
                            else if (choice == 4) {
                                database.GetWorker(username, password).ShowNotificationBox();
                            }
                            else if (choice == 5) {
                                database.GetWorker(username, password).ShowCv();
                            }
                            else if (choice == 6) {
                                break;
                            }
                            else {
                                Console.WriteLine("Invalid choice!");
                            }
                        }

                    }
                    else if (user_check == "Employer") {
                        while (true) {
                            Console.WriteLine("\n<<<<< Employer Menu >>>>>");
                            Console.WriteLine("1. Add Vacancy");
                            Console.WriteLine("2. Show Vacancies");
                            Console.WriteLine("3. Show Notifications");
                            Console.WriteLine("4. Accepting a worker");
                            Console.WriteLine("5. Exit");

                            Console.Write("Choose: ");
                            int choice = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine();
                            if (choice == 1) {
                                Console.Write("Title: ");
                                string title = Console.ReadLine();

                                Console.Write("Description: ");
                                string description = (Console.ReadLine());

                                Console.Write("City: ");
                                string city = Console.ReadLine();

                                Console.Write("Salary: ");
                                double salary = Convert.ToDouble((Console.ReadLine()));

                                Console.Write("Experience (year): ");
                                int experience = Convert.ToInt32((Console.ReadLine()));

                                Vacancy new_vacancy = new Vacancy(
                                    title,
                                    city,
                                    salary,
                                    experience,
                                    description
                                );

                                database.GetEmployer(username, password).AddVacancy(new_vacancy);
                                MyJsonSerializer(database);


                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine("Vacancy added successfully!");
                                Console.ResetColor();
                            }
                            else if (choice == 2) {
                                database.GetEmployer(username, password).ShowVacancies();
                            }
                            else if (choice == 3) {
                                database.GetEmployer(username, password).Show_Box();
                                Console.WriteLine();
                            }
                            else if (choice == 4) {
                                var employers_vacancy_choice = database.GetEmployer(username, password);
                                employers_vacancy_choice.Show_Box();

                                Console.Write("Choose vacancy(Choosing By Number)\nChoose:");
                                int vac_choice = Convert.ToInt32(Console.ReadLine());


                                Notification notification = new Notification(
                                    "Recruitment process",
                                    "Your application have been accepted !!!"
                                ) { };


                                database.SendApplyingMessageToWorker(username, password, notification, vac_choice);
                                database.AcceptApplication(username, password, vac_choice);
                                MyJsonSerializer(database);
                            }
                            else if (choice == 5) {
                                break;
                            }
                            else {
                                Console.WriteLine("Invalid choice!");
                            }
                        }

                    }
                    else {
                        Console.WriteLine($"\nUsername/Password is incorrect !!!\n");
                    }
                }
                catch (Exception ex) {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("------------------------------------------");
                    Console.WriteLine(ex.Message);
                    Console.WriteLine("------------------------------------------");
                    Console.ResetColor();
                }

            }
        }
    }
}
