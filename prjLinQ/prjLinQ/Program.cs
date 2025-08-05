namespace prjLinQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] names = { "BillyJean", "StevieWonder", "JamesDean", "Mahonie" };
            //LiNq
            var myLinqQuery = from name in names where name.Length > 4 select name;
            foreach (var name in names)
            {
                Console.WriteLine(name + " \n");
            }
            Student[] studentArray =
            {
            new Student() {studentID = 1, studentName = "John", age = 18},
            new Student() {studentID = 2, studentName = "Steve", age = 21},
            new Student() {studentID = 3, studentName = "Bill", age = 25},
            new Student() {studentID = 4, studentName = "Ram", age = 20},
            new Student() {studentID = 5, studentName = "Ron", age = 31},
            new Student() {studentID = 6, studentName = "Chris", age = 17},
            new Student() {studentID = 1, studentName = "Rob", age = 19}
            };

            //find the teen

            Student[] teenAgerStudents = studentArray.Where(s => s.age > 12 && s.age < 20).ToArray();
            //
            

            foreach( var teen in teenAgerStudents)
            {
                Console.WriteLine(teen.studentID+ " " +teen.studentName+" "+teen.age + "\n");
            }


            //First student whose name is Bill

            Student Bill = studentArray.Where(s => s.studentName == "Bill").FirstOrDefault();

            Console.WriteLine(Bill.studentID + " " + Bill.studentName + " " + Bill.age + "\n");

            //Find the student is equal to 5

            Student studentID = studentArray.Where(s => s.studentID == 5).FirstOrDefault();

            Console.WriteLine(studentID.studentID + " " + studentID.studentName + " " + studentID.age + "\n");

        }
    }
}
