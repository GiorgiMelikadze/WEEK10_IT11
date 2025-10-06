namespace WEEK10_IT11
{
    internal class Program
    {
        #region Encapsulation:

        //static void Main(string[] args)
        //{
        //    var course = new Course();
        //    course.EnrollInCourse();
        //}

        //class Course
        //{
        //    private void PassEnglishTest()
        //    {
        //        Console.WriteLine("Please, provide your grade.");
        //    }

        //    public void EnrollInCourse()
        //    {
        //        PassEnglishTest();
        //        Console.WriteLine("You are enrolled in the course.");
        //    }
        //}
        #endregion

        #region Polymorphism:

        //static void Main(string[] args)
        //{
        //    var methodOverload = new MethodOverload();
        //    methodOverload.Log();
        //    methodOverload.Log("A");
        //    methodOverload.Log("B", 299);

        //    var ex = new Exception("Something went wrong");
        //    methodOverload.Log("C", 500, ex);
        //}

        //static void Main(string[] args)
        //{
        //    var motorVehicle = new MotorVehicle();
        //    Console.WriteLine(motorVehicle.GetNumberOfWheels());

        //    var car = new Car();
        //    Console.WriteLine(car.GetNumberOfWheels());

        //    var bike = new Bike();
        //    Console.WriteLine(bike.GetNumberOfWheels());
        //}

        //class MotorVehicle
        //{
        //    public virtual string GetNumberOfWheels() => "I can have 4 wheels";
        //}

        //class Car : MotorVehicle
        //{
        //    public virtual string GetNumberOfWheels() => "I have 4 wheels";
        //}

        //class Bike : MotorVehicle
        //{
        //    public virtual string GetNumberOfWheels() => "I have 2 wheels";
        //}

        #endregion

        #region Abstraction:

        //static void Main(string[] args)
        //{
        //    //var abstractObject = new DerivedClass();
        //    //abstractObject.SimpleMethod();
        //    //abstractObject.VirtualMethod();
        //    //abstractObject.AbstractMethod();

        //    var concreteObject = new ConcreteClass();
        //    concreteObject.MethodB();
        //    concreteObject.MethodA();

        //    var concreteObject1 = new ConcreteClass();
        //    concreteObject1.MethodB();
        //    concreteObject1.MethodA();

        //    ConcreteClass concreteObject2 = new ConcreteClass();
        //    concreteObject2.MethodB();
        //    concreteObject2.MethodA();

        //    AbstractClassB concreteObject3 = new ConcreteClass();
        //    concreteObject3.MethodB();
        //    concreteObject3.MethodA();

        //    AbstractClassA concreteObject4 = new ConcreteClass();
        //    //concreteObject4.MethodB(); // error
        //    concreteObject4.MethodA();
        //}

        //abstract class AbstractClassA
        //{
        //    public abstract void MethodA();
        //}

        //abstract class AbstractClassB : AbstractClassA
        //{
        //    public abstract void MethodB();
        //}

        //class ConcreteClass : AbstractClassB
        //{
        //    public override void MethodA()
        //    {

        //    }

        //    public override void MethodB()
        //    {

        //    }
        //}

        #endregion

        #region Abstract Properties:

        //static void Main(string[] args)
        //{
        //    var bmw = new BMW()
        //    {
        //        Name = "X5",
        //        Description = "This is a BMW X5"
        //    };
        //    bmw.Start();
        //}

        //abstract class Vehicle
        //{
        //    public string Name { get; set; }
        //    public abstract string Description { get; set; }

        //    public abstract void Start();
        //}

        //class BMW : Vehicle
        //{
        //    public override void Start()
        //    {
        //        Console.WriteLine("please start engine");
        //        Console.WriteLine($"Starting vehicle {base.Name}");
        //        Console.WriteLine(Description);
        //    }

        //    string description = "";

        //    public override string Description { 
        //        get { return description; }
        //        set { description = value; } 
        //    }
        //}

        #endregion

        #region Interfaces:

        //static void Main(string[] args)
        //{
        //    var obj = new DoSomething();
        //    obj.A();
        //    obj.B();

        //    DoSomething obj1 = new DoSomething();
        //    obj1.A();
        //    obj1.B();

        //    IA obj2 = new DoSomething();
        //    obj2.A();
        //    //obj2.B();

        //    IB obj3 = new DoSomething();
        //    obj3.A();
        //    obj3.B();

        //    var john = new John();
        //    john.Study();
        //    john.AttendClass();
        //    john.DoHomework();
        //    john.DoExercise();

        //    var nick = new Nick();
        //    nick.Study();
        //    nick.AttendClass();
        //    nick.DoHomework();
        //    nick.DoExercise();

        //}

        ////public interface IDatabaseServer
        ////{
        ////    void Connect();

        ////    void Disconnect();
        ////}

        ////public class Oracle : IDatabaseServer
        ////{
        ////    public void Connect()
        ////    {

        ////    }
        ////    public void Disconnect()
        ////    {

        ////    }
        ////}

        ////public class MsSql : IDatabaseServer
        ////{
        ////    public void Connect()
        ////    {

        ////    }
        ////    public void Disconnect()
        ////    {

        ////    }
        ////}

        //interface IA
        //{
        //    void A();
        //}

        //interface IB : IA
        //{
        //    void B();
        //}

        //class DoSomething : IB
        //{
        //    public void A()
        //    {
        //        Console.WriteLine("A");
        //    }
        //    public void B()
        //    {
        //        Console.WriteLine("B");
        //    }
        //}

        //interface IDoHomework
        //{
        //    void DoHomework();
        //}
        //interface IGoToGym
        //{
        //    void DoExercise();
        //}

        //abstract class Student
        //{
        //    public int id { get; set; }

        //    public virtual void Study()
        //    {
        //        Console.WriteLine("Student is studying");
        //    }
        //    public abstract void AttendClass();
        //}

        //class John : Student, IDoHomework, IGoToGym
        //{
        //    public override void Study()
        //    {
        //        Console.WriteLine("I study well");
        //    }
        //    public override void AttendClass()
        //    {
        //        Console.WriteLine("I attend class");
        //    }
        //    public void DoHomework()
        //    {
        //        Console.WriteLine("I am doing homework");
        //    }
        //    public void DoExercise()
        //    {
        //        Console.WriteLine("I go to gym");
        //    }
        //}

        //class Nick : Student, IDoHomework, IGoToGym
        //{
        //    public override void Study()
        //    {
        //        Console.WriteLine("I do not study well");
        //    }
        //    public override void AttendClass()
        //    {
        //        Console.WriteLine("I do not attend class");
        //    }
        //    public void DoHomework()
        //    {
        //        Console.WriteLine("I do not do homework");
        //    }
        //    public void DoExercise()
        //    {
        //        Console.WriteLine("I go to gym");
        //    }
        //}
        #endregion

        #region School App:

        //static void Main(string[] args)
        //{
        //    var mathTeacher = new MathTeacher()
        //    {
        //        Id = 1,
        //        LastName = "Smith",
        //        Name = "John"
        //    };
        //    mathTeacher.PrepareLesson();
        //    mathTeacher.Teach();

        //    var englishTeacher = new EnglishTeacher()
        //    {
        //        Id = 2,
        //        LastName = "Brown",
        //        Name = "Alice"
        //    };
        //    englishTeacher.PrepareLesson();
        //    englishTeacher.Teach();
        //    englishTeacher.DoExtracurricular();

        //    Test.Test1();

        //    var test = new Test();
        //    //test.Test1(); //cannot call static method on onject, but only class
        //}
        //class Test
        //{
        //    public static void Test1()
        //    {
        //        Console.WriteLine("Salam!");
        //    }
        //}
        //public abstract class Teacher
        //{
        //    public int Id { get; set; }
        //    public string Name { get; set; }
        //    public string LastName { get; set; }

        //    public abstract void Teach();

        //    public virtual void PrepareLesson()
        //    {
        //        Console.WriteLine("Prepare Lesson");
        //    }
        //}

        //public interface IExtracurricular
        //{
        //    void DoExtracurricular();
        //}

        //public class MathTeacher : Teacher
        //{
        //    public override void Teach()
        //    {
        //        Console.WriteLine("I teach math");
        //    }
        //}

        //public class EnglishTeacher : Teacher, IExtracurricular
        //{
        //    public override void Teach()
        //    {
        //        Console.WriteLine("I teach English");
        //    }

        //    public void DoExtracurricular()
        //    {
        //        Console.WriteLine("I prepare after school hours");
        //    }
        //}

        #endregion
    }
}
