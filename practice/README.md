&#x20;**OOP Practice – Library System**



This is a simple C# console application that demonstrates the main OOP concepts using a library example. It creates three different library items: a printed book, a magazine, and a DVD. The program displays each item's title and how many days it can be borrowed for.



* How to run:

dotnet run --project practice/OopPractice



* **Encapsulation**



\- What it means: Encapsulation means protecting the data inside a class and controlling how it can be accessed or changed.

\- Where it is in my code: In the `LibraryItem` class, I used `public string Title { get; }`. This means other parts of the program can read the title but cannot change it after the object is created. This helps prevent unwanted changes.

\- What would go wrong without it: Other parts of the program could change the title whenever they wanted, which could cause incorrect or unexpected information.



* **Inheritance**



\- What it means: Inheritance allows one class to take properties and methods from another class, so I don't have to write the same code again.

\- Where it is in my code: The `PrintedBook`, `Magazine`, and `Dvd` classes inherit from `LibraryItem`. For example, `Dvd(string title) : LibraryItem(title)` means the DVD gets the `Title` property from the parent class without having to create it again.

\- What would go wrong without it: I would have to write the same title property and other shared code separately in every class, making the code longer and less organized.



* &#x20;**Polymorphism**



\- What it means: Polymorphism allows different classes to use the same property or method but give different results depending on the object.

\- Where it is in my code: In the `foreach` loop, I use the same `item.LoanDays` property for all library items. Each item gives a different result: the printed book returns 14 days, the magazine returns 7 days, and the DVD returns 3 days. I added the DVD without needing to change the loop.

\- What would go wrong without it: I would need to write separate code for each type of item instead of using one loop to handle them all.



* &#x20;**Abstraction**



\- What it means: Abstraction means hiding unnecessary details and showing only what is important. It also allows us to define what a class must provide without deciding exactly how it works.

\- Where it is in my code: In the `LibraryItem` class, I used `abstract int LoanDays { get; }`. This forces every class that inherits from `LibraryItem` to provide its own loan period. For example, `PrintedBook` returns 14, `Magazine` returns 7, and `Dvd` returns 3.

\- What would go wrong without it: A new library item could be created without defining its loan period, which would make the program less consistent.

