# Shape Calculation System

A simple C# Console Application that calculates the area and perimeter of geometric shapes using abstraction, inheritance, polymorphism, properties, and method overriding.

## Features

* Calculate Circle area and perimeter
* Calculate Rectangle area and perimeter
* Accept dimensions from the user
* Use an abstract `Shape` base class
* Override `Area()` and `Perimeter()` for each shape
* Use properties for shape dimensions
* Use console colors for presentation

## Code Structure

Shape (Abstract Class)
 ├── Area()
 └── Perimeter()
       │
       ├── Circle : Shape
       │    ├── Radius
       │    ├── Area()
       │    └── Perimeter()
       │
       └── Rectangle : Shape
            ├── Length
            ├── Width
            ├── Area()
            └── Perimeter()

Calculation
 └── Main()
      ├── Get Circle Radius
      ├── Calculate Circle
      ├── Get Rectangle Dimensions
      └── Calculate Rectangle


## OOP Concepts Used

* Abstraction — `Shape` defines `Area()` and `Perimeter()` as abstract methods.
* Inheritance — `Circle` and `Rectangle` inherit from `Shape`.
* Polymorphism — Each shape provides its own implementation of the abstract methods.
* Method Overriding — `Area()` and `Perimeter()` are overridden in both classes.
* Encapsulation — Shape dimensions are managed through properties.
* Constructors — Initialize radius, length, and width.

## Formulas

*Circle*

Area = π × radius²
Perimeter = 2 × π × radius

*Rectangle*
Area = length × width
Perimeter = 2 × (length + width)


## Sample Output

---Circle---

Enter the radius of the circle: 5
Area of Circle: 78.53981633974483
Perimeter of Circle: 31.41592653589793

---Rectangle---

Enter the length of the rectangle: 10
Enter the width of the rectangle: 5
Area of Rectangle: 50

## Technologies

**C# • .NET Console Application • OOP • Abstraction • Inheritance • Polymorphism • Encapsulation • Abstract Classes • Method Overriding • Properties • Console I/O**
