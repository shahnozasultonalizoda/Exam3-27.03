//task1

//farki list az massiv dar on ast ki agar mo ba masiv darozi dihem fakat cheni daroziash malum0t dobavit carda metavonem
//dar list boshad inhel nest agar  dohil kunem kor mekunad 
//misol massiv va listi addadhoi  mo daroziashon 10 boshad mo nametavonem ba massiv 11-um addaro dohil kunem to razmeri masivmona digar nakunem 
//dar list metavonem chan adade ki mehohem dobavit kunem

//task2

//Inheritace - in vakte ki ak klas ba digar classho meros medihad ,
//misol animal metavonad ba chad namudi hauvonho meros dihad va husisathoe
// ki ba hamashon taaluk dorad dar clasi merosdihanda navista dar classhoi bachagi istifoda kunem

//task3
//polimorphizm - in prinsipi oop meboshad ki baroi oson kardan va takror nashudani kod istifoda meshavad 
//misol mo chad to figurahoi geometri dorem boed masohatshna bevem ammo formula fark dorad dar injo polymorphism
//istifoda meshavad 

//Virtual Methods - in metode meboshad va metode gi dar clasi asosi soxtem m dar klasi bachagi bo override ferid meknem va metonem tanashro digar kunem ;

//Task4
//
//Abtract class - new karda nameshvad , klassi bachagiash nametavonad abstractni shuda;
//Abstract methods - classi abstract meshavad , metot tana nadorad, dar klassi bachagi mettodro hatman menavisem bo override;

//Task5
using exam3;

Student student = new Student("Abdullo" , "Rudaki 32" , "C#" , 2002 , 3000);
System.Console.WriteLine(student.ToString());

Staff staff = new Staff("Umed" , "hofiza Sherozi 43" , "maktabi 8" , 4000);
System.Console.WriteLine(staff.ToString());



//task6
// System.Console.Write("Enter Dog Name : ");
// string name = Console.ReadLine();
// Dog dog = new Dog(name);
// System.Console.Write($"Name : {name} \ngreet : ");
// dog.Greets();

// System.Console.Write("Enter Cat Name : ");
// string nameCate = Console.ReadLine();
// Cat cat = new Cat(nameCate);
// System.Console.Write($"Name : {nameCate} \ngreet : ");
// cat.Greets();

// System.Console.Write("Enter BigDog Name : ");
// string BigDogname = Console.ReadLine();
// BigDog bigDog = new BigDog(BigDogname);
// System.Console.Write($"Name : {BigDogname} \ngreet : ");
// bigDog.Greets();





//task7

List<int> list = new List<int>() {1, 0, 5, -4, 5, 10 ,-80, 24, 0, -4, 100, 24, 45, 6, -1};
//1

// int max = list.Max();
// System.Console.WriteLine(max);

//2

// System.Console.WriteLine(string.Join(", " , list.Distinct()));

//3

// list.Sort();
// foreach (var item in list)
// {
//     System.Console.Write(item + " ");
// }

//4
// for(int i=0; i<list.Count; i++)
// {
//     if(list[i] < 0)
//     list[i]=0;
// }

// System.Console.WriteLine(string.Join(" , " , list));
