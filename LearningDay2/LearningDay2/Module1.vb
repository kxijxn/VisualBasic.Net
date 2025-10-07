Module Module1

    Sub Main()
        '1. Working with More Data Types

        'Goal: Practice different data types And conversions.

        'Instructions:

        'Ask the user for their favorite number (decimal), whether they Like pizza (boolean), And their initial (char).

        'Print all the values back to the screen.

        'Console.WriteLine("What is your favorite number?")
        'Dim favNumber As Decimal = Decimal.Parse(Console.ReadLine())

        'Console.WriteLine("Do you like pizza? (True/False)")
        'Dim favFood As Boolean = Boolean.Parse(Console.ReadLine())

        'Console.WriteLine("What is your initial?")
        'Dim initial As Char = Char.Parse(Console.ReadLine())

        'Console.WriteLine("Your favorite number is: " & favNumber)
        'Console.WriteLine("You like pizza: " & favFood)
        'Console.WriteLine("Your initial is: " & initial)

        'Syntax to declare array

        'Dim numbers(5) As Integer

        'Initializing an array

        'Dim array = New Integer() {1, 2, 3, 4, 5}

        '2. Create And work with arrays.

        'Instructions:

        'Create an array of 5 integers.

        'Ask the user to enter 5 numbers And store them in the array.

        'Print all numbers from the array.

        'Dim numbers(4) As Integer

        'For i As Integer = 0 To 4
        '    Console.WriteLine("Enter number " & (i + 1) & ":")
        '    numbers(i) = Integer.Parse(Console.ReadLine())
        'Next

        'Console.WriteLine("You entered the following numbers:")
        'For i As Integer = 0 To 4
        '    Console.WriteLine(numbers(i))
        'Next

        'Goal: Use control structures for branching And looping.

        'Instructions:

        'Write a program that takes a number And prints whether it's positive, negative, or zero using If-Else. (Can use Select case)

        'Create a For loop to sum up the first 10 positive integers.

        'Console.WriteLine("Enter a number:")
        'Dim number As Integer = Integer.Parse(Console.ReadLine())

        'If number > 0 Then
        '    Console.WriteLine("The number is positive.")

        'ElseIf number < 0 Then
        '    Console.WriteLine("The number is negative.")
        'Else
        '    Console.WriteLine("The number is zero.")
        'End If

        'Select Case True
        '    Case number > 0
        '        Console.WriteLine("The number is positive.")
        '    Case number < 0
        '        Console.WriteLine("The number is negative.")
        '    Case Else
        '        Console.WriteLine("The number is zero.")
        'End Select

        'Dim sum As Integer = 0

        'For i As Integer = 0 To 10
        '    sum += i
        'Next

        'Console.WriteLine("The sum of the first 10 positive integers is: " & sum)

        'Goal: Create reusable functions And subroutines.

        'Instructions:

        'Write a Function that takes two integers And returns their sum.

        'Write a Sub that prints "Hello, world!" And call it in Main().

        Console.WriteLine("Enter 1st number")
        Dim num1 As Integer = Integer.Parse(Console.ReadLine())

        Console.WriteLine("Enter 2nd number")
        Dim num2 As Integer = Integer.Parse(Console.ReadLine())

        Dim result As Integer = Sum(num1, num2)
        Console.WriteLine("The sum of 5 And 10 is: " & result)

        GreetUser()

    End Sub

    'Function
    Function Sum(a As Integer, b As Integer) As Integer
        Return a + b
    End Function

    'Subroutine
    Sub GreetUser()
        Console.WriteLine("Hello, world!")
    End Sub

End Module
