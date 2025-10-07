Imports System.Reflection
Imports System.Runtime.Remoting.Services

Module Module1

    Sub Main()
        'Goal:   Practice reading input And printing output.

        'Instructions:

        '        Ask the user for their first name.

        'Greet them by saying, "Hello, [name]!"

        'Console.WriteLine("Hello! What is your first name!")
        'Dim name As String = Console.ReadLine()
        'Console.WriteLine("Hello, " & name & "!")

        'Goal:   Practice reading an integer And using conditional logic.

        'Instructions:

        '        Ask the user for their age.

        'If they Then are 18 Or older, print "You are an adult."

        'If they Then are under 18, print "You are a minor."

        'Console.WriteLine("How old are you?")
        'Dim age As Integer = Integer.Parse(Console.ReadLine())

        'If age >= 18 Then
        '    Console.WriteLine("You are an adult.")
        'Else
        '    Console.WriteLine("You are a minor.")
        'End If

        'For boolean types, select case should be true or false

        'Select Case age >= 18
        '    Case True
        '        Console.WriteLine("You are an adult.")
        '    Case False
        '        Console.WriteLine("You are a minor.")
        'End Select

        'Goal:   Practice basic math operations.

        'Instructions:

        '        Ask the user for two numbers.

        'Perform And display the sum, difference, product, And division of the two numbers.

        '    Console.WriteLine("Enter the first number")
        '    Dim int1 As Integer = Integer.Parse(Console.ReadLine())
        '    Console.WriteLine("Enter the second number")
        '    Dim int2 As Integer = Integer.Parse(Console.ReadLine())


        '    Console.WriteLine("The sum is " & (int1 + int2))
        '    Console.WriteLine("The difference is " & (int1 - int2))
        '    Console.WriteLine("The product is " & (int1 * int2))

        'Goal:   Use modulus operator (Mod).

        '        Instructions:

        '        Ask the user to input a number.

        '        Check If the number Is even Or odd, And display the result.

        'Console.WriteLine("Enter a number")
        'Dim num As Integer = Integer.Parse(Console.ReadLine())

        'Select Case num Mod 2
        '    Case 0
        '        Console.WriteLine("Even number")
        '    Case 1
        '        Console.WriteLine("Odd number")
        '    Case Else
        '        Console.WriteLine("Not a valid number")
        'End Select


        'For i As Integer = 1 To 10
        '    Console.WriteLine(i)
        'Next


        'Console.WriteLine("Enter a number")
        'Dim number As Integer = Integer.Parse(Console.ReadLine())

        'If number Mod 3 = 0 Then
        '    Console.WriteLine(number & " is a multiple of 3")

        'ElseIf number Mod 5 = 0 Then
        '    Console.WriteLine(number & " is a multiple of 5")
        'Else
        '    Console.WriteLine(number & " is not a multiple of 3 or multiple of 5")
        'End If

        'Select Case True
        '    Case number Mod 3 = 0
        '        Console.WriteLine(number & " is a multiple of 3")
        '    Case number Mod 5 = 0
        '        Console.WriteLine(number & " is a multiple of 5")
        '    Case Else
        '        Console.WriteLine(number & " is not a multiple of 3 or multiple of 5")
        'End Select

        'Console.WriteLine("Enter 1st number")
        'Dim num1 As Integer = Integer.Parse(Console.ReadLine())
        'Console.WriteLine("Enter 2nd number")
        'Dim num2 As Integer = Integer.Parse(Console.ReadLine())
        'Console.WriteLine("Enter operation")
        'Dim operation As String = Console.ReadLine().Trim()

        'Select Case operation
        '    Case "+"
        '        Console.WriteLine("The sum is " & (num1 + num2))
        '    Case "-"
        '        Console.WriteLine("The difference is " & (num1 - num2))
        '    Case "*"
        '        Console.WriteLine("The product is " & (num1 * num2))
        '    Case "/"
        '        If num2 <> 0 Then
        '            Console.WriteLine("The quotient is " & (num1 / num2))
        '        Else
        '            Console.WriteLine("Division by zero is not allowed.")
        '        End If
        '    Case Else
        '        Console.WriteLine("Invalid operation")
        'End Select

        'Console.WriteLine("Enter a sentence")
        'Dim sentence As String = Console.ReadLine().Replace(" ", "")

        'Dim count As Integer = sentence.Length

        'Console.WriteLine("The length of the sentence is " & count & " characters.")

        'Console.WriteLine("Enter your age")
        'Dim age As Integer = Integer.Parse(Console.ReadLine())

        'Select Case age >= 18
        '    Case True
        '        Console.WriteLine("You are eligible to vote!")
        '    Case False
        '        Console.WriteLine("You are not eligible to vote!")
        'End Select

        'Exercise 5: Sum of Numbers

        'Ask the user how many numbers they want to sum.

        'Let the user input each number one by one.

        'Calculate the total sum of all numbers And display it.

        'Console.WriteLine("How many numbers do you want to sum?")
        'Dim count As Integer = Integer.Parse(Console.ReadLine())

        'Dim sum As Integer = 0

        'For i As Integer = 1 To count
        '    Console.WriteLine("Enter number " & i & ":")
        '    Dim number As Integer = Integer.Parse(Console.ReadLine())
        '    sum += number
        'Next

        'Console.WriteLine("The total sum is " & sum)

        Console.WriteLine("Enter a number to repeat the sentence:")
        Dim repeatcount As Integer = Integer.Parse(Console.ReadLine())

        Console.WriteLine("Enter a sentence to repeat:")
        Dim sentence As String = Console.ReadLine()

        For i As Integer = 1 To repeatcount
            Console.WriteLine(sentence)
        Next

    End Sub

End Module
