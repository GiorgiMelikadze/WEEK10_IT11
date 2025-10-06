using System.ComponentModel.Design;

namespace Homework
{
    internal class Program
    {
        #region Task 1:

        //static void Main(string[] args)
        //{
        //    var oneOfTheFileWorkers = new OneOfTheFileWorkers();
        //    oneOfTheFileWorkers.Write();
        //    oneOfTheFileWorkers.Read();
        //    oneOfTheFileWorkers.Delete();
        //    oneOfTheFileWorkers.Edit();            
        //}

        //abstract class FileWorker
        //{
        //    int fileMaxSize = 128;
        //    public int FileMaxSize
        //    {
        //        get { return fileMaxSize; }
        //        set { fileMaxSize = value; }
        //    }
        //    public abstract string Resolution { get; set; }

        //    public abstract void Read();
        //    public abstract void Write();
        //    public abstract void Edit();
        //    public abstract void Delete();
        //}

        //class OneOfTheFileWorkers : FileWorker
        //{
        //    string resolution = "txt";
        //    public override string Resolution
        //    {
        //        get { return resolution; }
        //        set { resolution = value; }
        //    }

        //    public override void Read() { Console.WriteLine($"I can read from {Resolution} file with max storage {FileMaxSize}"); }
        //    public override void Write() { Console.WriteLine($"I can write to {Resolution} file with max storage {FileMaxSize}"); }            
        //    public override void Edit() { Console.WriteLine($"I can edit {Resolution} file with max storage {FileMaxSize}"); }
        //    public override void Delete() { Console.WriteLine($"I can write to {Resolution} file with max storage {FileMaxSize}"); }
        //}

        #endregion

        #region Task 2 (INCORRECT) :

        static void Main(string[] args)
        {
            int month = 10;
            double amountPerMonth = 1500;

            var bank = new Bank();

            if (bank.CheckUserHistory())
            {
                bank.CalculateLoanPercent();
            }

            var microFinance = new MicroFinance();

            if (microFinance.CheckUserHistory())
            {
                microFinance.CalculateLoanPercent();
            }

        }

        public interface IFinanceOperations
        {
            bool CheckUserHistory();
            int CalculateLoanPercent(int Month, double AmountPerMonth);            
        }

        public class Bank : IFinanceOperations
        {
            public bool CheckUserHistory()
            {
                var random = new Random();
                return random.Next(2) == 0;
            }            
            
            public int Month { get; set; }            
            public double AmountPerMonth { get; set; }

            public void CalculateLoanPercent()
            {
                var totalAmount = Month * ((int)AmountPerMonth * 5 / 100);
                Console.WriteLine($"In a {Month} months period the customer has to pay {totalAmount}$.");
            }

            // DO NOT UNDERSTAND THIS
            public int CalculateLoanPercent(int Month, double AmountPerMonth)
            {
                return Month;
            }
        }

        public class MicroFinance : IFinanceOperations
        {
            public bool CheckUserHistory()
            {
                return true;
            }

            public int Month { get; set; }
            public double AmountPerMonth { get; set; }

            public void CalculateLoanPercent()
            {
                var totalAmount = Month * (4 + (int)AmountPerMonth * 10 / 100);
                Console.WriteLine($"In a {Month} months period the customer has to pay {totalAmount}$.");
            }

            // DO NOT UNDERSTAND THIS
            public int CalculateLoanPercent(int Month, double AmountPerMonth)
            {
                return Month;
            }

        }


        #endregion
    }
}
