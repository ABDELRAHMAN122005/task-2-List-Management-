namespace task_2_List_Management_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int>();
            char choice;

            do
            {
                Console.WriteLine("Menu Options:");

                Console.WriteLine("P - Print numbers");
                Console.WriteLine("A - Add a number");


                Console.WriteLine("M - Display mean of the numbers");


                Console.WriteLine("S - Display the smallest number");
                Console.WriteLine("L - Display the largest number");


                Console.WriteLine("F - Find a number in the list");

                Console.WriteLine("C - Clear the list");

                Console.WriteLine("Q - Quit");

                Console.Write("Enter your choice: ");

                string ch = Console.ReadLine();

                if (ch.Length == 0)
                {
                    choice = ' ';
                }
                else
                {
                    choice = char.ToUpper(ch[0]);
                }

                switch (choice)
                {


                    case 'P':
                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("the list is empty");
                        }

                        else
                        {
                            Console.Write("[ ");
                            for (int i = 0; i < numbers.Count; i++)

                            {

                                Console.Write(numbers[i] + " ");


                            }
                            Console.Write("]");
                        }
                        break;

                    case 'A':

                        Console.Write("Enter an integer to add: ");

                        int num = Convert.ToInt32(Console.ReadLine());


                        numbers.Add(num);

                        Console.WriteLine(num + " added");


                        break;

                    case 'M':
                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("Unable to calculate the mean - no data");
                        }
                        else
                        {
                            double sum = 0;

                            for (int i = 0; i < numbers.Count; i++)

                            {
                                sum += numbers[i];
                            }




                            Console.WriteLine("Mean: " + sum / numbers.Count);
                        }
                        break;

                    case 'S':


                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("Unable to determine the smallest number - list is empty");
                        }

                        else
                        {
                            int smaller = numbers[0];
                            for (int i = 1; i < numbers.Count; i++)
                            {
                                if (numbers[i] < smaller)
                                {
                                    smaller = numbers[i];
                                }
                            }
                            Console.WriteLine("The smallest number is " + smaller);
                        }
                        break;



                    case 'L':
                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("Unable to determine the largest number - list is empty");
                        }
                        else
                        {
                            int larger = numbers[0];
                            for (int i = 1; i < numbers.Count; i++)
                            {
                                if (numbers[i] > larger)
                                {
                                    larger = numbers[i];

                                }
                            }
                            Console.WriteLine("The largest number is " + larger);
                        }
                        break;






                    case 'F':
                        Console.Write("Enter a number to find: ");

                        int nom;
                        if (int.TryParse(Console.ReadLine(), out nom))
                        {
                            int index = -1;

                            for (int i = 0; i < numbers.Count; i++)
                            {
                                if (numbers[i] == nom)
                                {
                                    index = i;


                                    break;
                                }
                            }


                            if (index == -1)
                                Console.WriteLine(nom + " not found");


                            else
                                Console.WriteLine(nom + "   found at index   " + index);


                        }
                        else
                        {
                            Console.WriteLine("Invalid number");
                        }
                        break;




                    case 'C':
                        numbers.Clear();

                        Console.WriteLine("List cleared.");

                        break;

                    case 'Q':
                        Console.WriteLine("Goodbye");
                        break;




                    default:
                        Console.WriteLine("invalid select");
                        break;
                }

            } while (choice != 'Q');
        }
    }
}