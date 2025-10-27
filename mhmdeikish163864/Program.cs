using System;

class Person
{
    private string name;
    private int age = 10;

    public Person()
    {
        name = "NoName";
        age = 1;
    }
    public Person(string n, int age)
    {
        //setPerson(n, age);
        name = n;
        if (age > 0)
        {
            this.age = age;
        }
        else
        {
            System.Console.WriteLine("Error: age must ne greater than 0");
        }
    }

    public virtual void print()//virtual
    {
        System.Console.WriteLine("name: " + name + " age: " + age);
    }

    public void setPerson(string n, int age)
    {
        name = n;
        //age = age; Error
        if (age > 0)
            this.age = age;
        else
        {
            System.Console.WriteLine("Error: age must ne greater than 0");
        }
    }

    public string getName()
    {
        return name;
    }
    public int getAge()
    {
        return age;
    }

    public void setName(string name)
    {
        this.name = name;
    }
    public void setAge(int age)
    {
        if (age > 0)
        {
            this.age = age;
        }
        else
        {
            this.age = 0;
            System.Console.WriteLine("Error: age must be greater than 0");
        }
    }
}


class Employee : Person
{
    private double salary;
    public Employee()
    {
        salary = 300;
    }
    public Employee(string n, int a, double s) : base(n, a)
    {
        salary = s;
    }
    public void setEmployee(string na, int ag, double s)
    {
        salary = s;
        setPerson(na, ag);
    }
    public override void print()//override
    {
        base.print();
        System.Console.WriteLine("Salary: " + this.salary);
    }
}

class Program
{
    static void displayinfo(Person p)//static
    {
        Console.WriteLine(p.getAge());
        p.print();
    }
    static void Main(string[] args)
    {
        Person p1 = new Employee("ahmad",30,60);//employee e1=new person(); this is error
        p1.print();
        Person p2 = new Person("eikish",20);
        displayinfo(p2);
        Employee e1 = new Employee("ali", 60, 900);
        displayinfo(e1);
    }
}
