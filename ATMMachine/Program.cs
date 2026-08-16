namespace ATMMachine
{
    internal class Program
    {
        static void Main(string[] args)
        {

            /*
             Program, kullanıcıdan kullanıcı adı ve şifre bilgilerini alacak.
             En fazla 3 kez hatalı giriş yapabilir
             Para Yatırma, Para Çekme, Bakiye Sorgulama
            
             */
            string username, password;
            int right = 3;

            while (right > 0) 
            {
                Console.WriteLine("Please enter your username ");
                username = Console.ReadLine();
                Console.WriteLine("Please enter your password ");
                password = Console.ReadLine();


                if (username == "test" && password == "123")
                {

                    Console.WriteLine("Entered successful ! ");
                }
                else
                {
                    right--;

                    if (right == 0)
                    {
                        Console.WriteLine("Your account blocked !!! Call the bank please");
                        Console.WriteLine("==============================");
                    }
                    else { 
                    Console.WriteLine(" Wrong username or password, try again !");
                    Console.WriteLine($"Your rights for trail : {right}");
                    Console.WriteLine("==============================");
                }
                }


            }

            




        }
    }
}
