using UnityEngine;

// A base class to demonstrate polymorphism
// Other classes will inherit from this one and change how Speak works
public class Animal
{
    public virtual void Speak()
    {
        Debug.Log("The animal makes a sound.");
    }
}

// Dog inherits from Animal and overrides the Speak method
public class Dog : Animal
{
    public override void Speak()
    {
        Debug.Log("Woof!");
    }
}

// Cat also inherits from Animal and overrides the Speak method differently
public class Cat : Animal
{
    public override void Speak()
    {
        Debug.Log("Meow!");
    }
}

// This class name matches your file name NewMonoBehaviourScript
public class NewMonoBehaviourScript : MonoBehaviour
{
    // This is a field that holds our pet's current energy level
    private int petEnergy = 50;

    // Unity calls Start automatically once when you press Play
    void Start()
    {
        // Accessing the field to print the starting energy to the Console
        Debug.Log("Starting pet energy is " + petEnergy);

        // Calling a custom method and passing 25 as the parameter
        FeedPet(25);

        // Polymorphism in action
        // Both variables are typed as Animal, but they hold a Dog and a Cat
        Animal myFirstPet = new Dog();
        Animal mySecondPet = new Cat();

        // Even though we call the same Speak method on both, they behave differently
        myFirstPet.Speak();
        mySecondPet.Speak();
    }

    // A custom method that takes one integer parameter
    void FeedPet(int foodAmount)
    {
        // Modifying the petEnergy field by adding the foodAmount
        petEnergy = petEnergy + foodAmount;

        // Logging the result so we can observe the change in the Unity Console
        Debug.Log("Fed the pet. New energy level is " + petEnergy);
    }
}