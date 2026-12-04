# Notes pour la présentation / démo / Q&A (à ne pas rendre)

## Déroulé (1-2 min)
1. "My project is called Lab3Uml. It's a C# console application with a class called Car."
2. Montrer Program.cs : template classique complet, namespace renommé de MyApp en Lab3Uml.
3. Montrer Car.cs : propriétés -> constructeurs -> méthodes.
4. Lancer (F5) et commenter la sortie :
   - 2 voitures : une avec le constructeur à paramètres, une avec le constructeur par défaut
   - la Toyota accélère (50 puis 30 = 80 km/h), puis s'arrête
   - âge de la voiture calculé avec GetAge(2026) = 8 ans

## Questions probables (réponses en anglais)
- Data types used? string (text) and int (whole number).
- What is a class? A model (blueprint) that describes properties and methods.
- What is an object? An instance of a class, created with `new` (car1, car2).
- What is a property? A value of the object, with get (read) and set (write).
- Why two constructors? Create a car with or without initial values.
- void vs return value? A void method does something but returns nothing; GetAge() returns an int.
- What is a parameter? A value given to a method, like `amount` in Accelerate(int amount).
