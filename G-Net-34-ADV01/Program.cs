using System.ComponentModel;
using System.Data;

namespace G_Net_34_ADV01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1:
            //What is a generic class? Why use generics?
            //A generic class is a class that can work with any data type. It allows you to create a class that can be used with different types of data without having to write separate code for each type.
            //Generics provide type safety, code reusability, and improved performance by allowing you to create classes and methods that can operate on any data type while still maintaining type safety at compile time.


            #endregion

            #region Q2:
            //Write a generic class Container<T> with Add and Get methods.

            //Container<int> intContainer = new Container<int>(5);
            //intContainer.Add(10);
            //intContainer.Add(20);
            //intContainer.Add(30);


            //Console.WriteLine($"Output Container{ intContainer.Get(1)}"); // Output


            #endregion

            #region Q3:
            //What are multiple type parameters? Write Pair<TKey, TValue>?
            //Multiple type parameters allow you to define a generic class or method that can work with more than one type. This is useful when you want to create a class or method that needs to work with multiple types of data.
            //Pair<TKey, TValue> is a generic class that can hold a pair of values, where TKey is the type of the key and TValue is the type of the value. This class can be used to create pairs of any types, such as string and int, or int and double.

            //Example:

            //Pair<string, int> pair = new Pair<string, int>("Age", 30);
            //pair.Display();

            //Pair<string, double> pair2 = new Pair<string, double>("Price",55.88);
            //pair2.Display();
            #endregion

            #region Q4:
            //What is a generic method? Write Swap<T> method.
            //A generic method is a method that can work with any data type. It allows you to create a method that can be used with different types of data without having to write separate code for each type.
            //The Swap<T> method is a generic method that takes two parameters of the same type and swaps their values. This method can be used to swap values of any data type.

            //Example:
            //Swap<int> intSwap = new Swap<int>(5, 10);
            //intSwap.SwapValues();
            //intSwap.Display();


            #endregion

            #region Q5:
            //Write a generic method FindMax<T> that finds maximum value

            //Example:
            //FindMax<int> intMax = new FindMax<int>(5, 10, 400, 20, 25);
            //intMax.Display();

            #endregion

            #region Q6:
            //What is a generic interface? Write IRepository<T>. 
            //A generic interface is an interface that can work with any data type. It allows you to create an interface that can be implemented by classes that work with different types of data without having to write separate code for each type.
            //IRepository<T> is a generic interface that defines methods for basic CRUD (Create, Read, Update, Delete) operations on a data repository. This interface can be implemented by classes that work with different types of data, such as a repository for products, customers, or orders.

            ////Example:
            //ProductRepository productRepository = new ProductRepository();
            //productRepository.Add(new Product { id = 1, Name = "Laptop", Price = 15000 });
            //productRepository.Add(new Product { id = 2, Name = "Mouse", Price = 200 });

            //// Get 
            //Product p = productRepository.Get(1);
            //Console.WriteLine("Product Name: " + p.Name);

            //// Update 
            //productRepository.Update(new Product { id = 1, Name = "Gaming Laptop", Price = 20000 });

            //Product updated = productRepository.Get(1);
            //Console.WriteLine("Updated Name: " + updated.Name);

            //// Delete 
            //productRepository.Delete(2);

            //Console.WriteLine("Product with Id 2 deleted");
            #endregion

            #region Q7:
            //What is the 'struct' constraint? Write an example.
            //The 'struct' constraint is a generic type constraint that specifies that the type parameter must be a value type (struct). This means that the type parameter can only be a struct and cannot be a class or an interface. The 'struct' constraint is used to ensure that the generic type can only be instantiated with value types, which can help improve performance and reduce memory usage.
            //
            //Example:
            //ValueContainer<int> intContainer = new ValueContainer<int>();
            //intContainer.Add(10);
            //intContainer.Add(20);
            //intContainer.Add(30);

            //Console.WriteLine($"Output ValueContainer: {intContainer.Get(5)}"); 
            #endregion

            #region Q8:
            //What is the 'class' constraint?
            //In C#, the class constraint is used in generic classes or methods to restrict the client code from passing any type argument that is not a reference type.
            //When you apply the class constraint to a generic type parameter, it means that the type argument must be a reference type (class, interface, delegate, or array). This constraint ensures that the generic type can only be instantiated with reference types, which can help prevent certain types of errors and improve code safety.

            //Example:
            //Repository<string> stringRepository = new Repository<string>();


            //stringRepository.Add("Hello");
            //stringRepository.Add("World");

            //Console.WriteLine(stringRepository.Get(1));
            //Console.WriteLine(stringRepository.Get(0));





            #endregion

            #region Q9:
            //What is the 'new()' constraint?
            //The 'new()' constraint is a generic type constraint in C# that specifies that the type parameter must have a public parameterless constructor. This means that any type argument used with this constraint must be able to be instantiated using the default constructor (i.e., without any parameters). The 'new()' constraint is often used when you want to create instances of the generic type within the generic class or method.

            //Example:
            //GenericFactory<Product2> productFactory = new GenericFactory<Product2>();

            //Product2 product = productFactory.CreateInstance();
            //Console.WriteLine($"Product created with Id: {product.Id}, Name: {product.Name}, Price: {product.Price}");

            #endregion

            #region Q10:
            //What is the interface constraint? Write an example.
            //The interface constraint is a generic type constraint in C# that specifies that the type parameter must implement a particular interface. This means that any type argument used with this constraint must implement the specified interface, which allows you to ensure that the generic type can only be instantiated with types that have certain capabilities defined by the interface.

            //Example:
            //Order order1 = new Order(1000);


            //DiscountProcesso<Order> processor = new DiscountProcesso<Order>();

            //processor.ProcessDiscount(order1, 10);

            //Order order2 = new Order(500);
            //processor.ProcessDiscount(order2, 20);


            #endregion

            #region Q11:
            //What is the base class constraint? Write an example.
            //The base class constraint is a generic type constraint in C# that specifies that the type parameter must be or derive from a specific base class. This means that any type argument used with this constraint must be a subclass of the specified base class, which allows you to ensure that the generic type can only be instantiated with types that share a common base class.

            //Example:
            //Repository2<Product3> repo = new Repository2<Product3>();

            //repo.Add(new Product3 { Id = 1, Name = "Laptop", Price = 1500 });
            //repo.Add(new Product3 { Id = 2, Name = "Mouse", Price = 50 });

            //Console.WriteLine("Before discount:");
            //repo.ShowAll();

            //repo.ApplyDiscountToAll(10);

            //Console.WriteLine("\nAfter 10% discount:");
            //repo.ShowAll();

            //Product3 newProduct = repo.CreateNew();
            //newProduct.Id = 3;
            //newProduct.Name = "Keyboard";
            //newProduct.Price = 120;
            //repo.Add(newProduct);

            //Console.WriteLine("\nAfter adding new product:");
            //repo.ShowAll();

            #endregion

            #region Q12:
            //How do you apply multiple constraints?
            //In C#, applying multiple constraints to a generic type parameter is done using the where keyword. When you have more than one requirement for a single type,

            //Example:
            //Garage<Car> myGarage = new Garage<Car>();

            //Car car1 = new Car { Model = "Toyota Corolla" };
            //Car car2 = new Car { Model = "Honda Civic" };

            //myGarage.AddVehicle(car1);
            //myGarage.AddVehicle(car2);

            //Console.WriteLine("Test driving all cars:");
            //myGarage.TestDriveAll();

            //Console.WriteLine("\nRefueling all cars by 20 liters:");
            //myGarage.RefuelAll(20);

            //Console.WriteLine("\nAdding a new car using CreateVehicle():");
            //Car car3 = myGarage.CreateVehicle();
            //car3.Model = "Ford Mustang";
            //myGarage.AddVehicle(car3);

            //myGarage.TestDriveAll();

            #endregion

            #region Q13:
            //What does the 'default' keyword do in generics?
            //The 'default' keyword in C# generics is used to return the default value of a type parameter. When you use 'default(T)', it returns the default value for the type T. For reference types, this is null; for numeric value types, this is zero; for bool,
            //this is false; and for structs, this is an instance with all fields set to their default values. The 'default' keyword is often used in generic methods or classes to provide a default value when a specific value is not provided.

            #endregion

            #region Q14:
            // Write a SafeList<T> that returns default when the index is invalid.
            //Example:
            //SafeList<int> numbers = new SafeList<int>();

            //numbers.Add(10);
            //numbers.Add(20);
            //numbers.Add(30);
            //Console.WriteLine(numbers.Get(0)); 
            //Console.WriteLine(numbers.Get(1)); 
            //Console.WriteLine(numbers.Get(5)); 
            #endregion

            #region Q15:
            //What is covariance?
            //Covariance is a concept in C# generics that allows you to use a more derived type than originally specified. It is applicable to reference types and is denoted by the 'out' keyword in generic type parameters. Covariance allows you to assign an instance of a more derived type to a variable of a less derived type, which can be useful when working with collections or interfaces that involve inheritance.

            //Explain the 'out' keyword.
            //The 'out' keyword in C# generics is used to indicate that a type parameter is covariant. This means that you can use a more derived type than the one specified when assigning to a variable of the generic type. The 'out' keyword allows for covariance in generic interfaces and delegates, enabling you to assign an instance of a more derived type to a variable of a less derived type, which can be particularly useful when working with collections or interfaces that involve inheritance.

            #endregion

            #region Q16:
            //What is contravariance?
            //Contravariance is a concept in C# generics that allows you to use a less derived type than originally specified. It is applicable to reference types and is denoted by the 'in' keyword in generic type parameters. Contravariance allows you to assign an instance of a less derived type to a variable of a more derived type, which can be useful when working with collections or interfaces that involve inheritance.

            //Explain the 'in' keyword.
            //The 'in' keyword in C# generics is used to indicate that a type parameter is contravariant. This means that you can use a less derived type than the one specified when assigning to a variable of the generic type. The 'in' keyword allows for contravariance in generic interfaces and delegates, enabling you to assign an instance of a less derived type to a variable of a more derived type, which can be particularly useful when working with collections or interfaces that involve inheritance.


            #endregion

            #region Q17:
            //What is the difference between covariance and contravariance?
            //Covariance allows you to use a more derived type than originally specified,
            //while contravariance allows you to use a less derived type than originally specified.
            //Covariance is denoted by the 'out' keyword, while contravariance is denoted by the 'in' keyword.
            //Covariance is useful when you want to assign an instance of a more derived type to a variable of a less derived type,
            //while contravariance is useful when you want to assign an instance of a less derived type to a variable of a more derived type.

            #endregion

            #region Q18:
            //How do static members work in generic types?
            //Static members in generic types are shared across all instances of the generic type, regardless of the type parameter.
            //This means that if you have a static member in a generic class, it will be the same for all instances of that class,
            //even if they are instantiated with different type parameters.
            //Static members are not specific to any particular type parameter and are accessed using the class name rather than an instance of the class.

            #endregion

            #region Q19:
            //How can you inherit from a generic class?
            //You can inherit from a generic class by specifying the type parameter in the derived class.
            //The derived class can either specify a specific type for the type parameter or can also be a generic class that takes its own type parameter.

            #endregion

            #region Q20:
            //Complete Exercise - Create a generic Cache<TKey, TValue>with Add, Get, Remove, Contains, and expiration support. 
            //Example:
            
            Cache<int, string> cache = new Cache<int, string>();

            cache.Add(1, "Laptop", 5); 
            cache.Add(2, "Mouse", 10);

            Console.WriteLine(cache.Get(1)); 

            Console.WriteLine(cache.Contains(2)); 

            cache.Remove(2);

            Console.WriteLine(cache.Contains(2)); 
            #endregion
        }
    }
}
