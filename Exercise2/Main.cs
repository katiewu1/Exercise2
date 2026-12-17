using System;
using System.Collections.Generic;
using System.IO.Pipes;
using System.Text;
using Exercise2.Abstractions;
using Exercise2.Helpers;

namespace Exercise2
{
    internal class Main
    {
        private IUI _ui;

        public Main(IUI ui)
        {
            _ui = ui;
        }

        public void Run()
        {
            bool contiuneApp = true;
            while (contiuneApp)
            {
                ShowMainMenu();

                string userInputSelection = _ui.GetInput();

                switch (userInputSelection)
                {
                    case MenuHelpers.Exit:
                        contiuneApp = false;
                        break;
                    case MenuHelpers.TicketPrice:
                        CheckTicketPrice();
                        break;
                    case MenuHelpers.GroupPricing:
                        GetGroupPricing();
                        break;
                    case MenuHelpers.PrintInput10Times:
                        // Print your input ten times. for-loop. Without new line, example output: 1. Input, 2. Input, 3. Input...
                        break;
                    case MenuHelpers.PrintThirdWord:
                        // User input a sentence, use Split(char). Split the sentence after each whitespace. Input should be saved as a var.
                        break;
                    default:
                        _ui.Print("Invalid choice. Please enter a valid option.");
                        break;
                }
            }
        }

        private void CheckTicketPrice()
        {
            uint age = Util.AskForUInt("What is your age?", _ui);

            if (age < 20)
            {
                _ui.Print($"Youth ticket price: {TicketPriceHelpers.Youth} kr");
            }
            else if (age > 64)
            {
                _ui.Print($"Senior ticket price: {TicketPriceHelpers.Senior} kr");
            }
            else
            {
                _ui.Print($"Adult ticket price: {TicketPriceHelpers.Adult} kr");
            }
        }

        private void GetGroupPricing()
        {
            uint NumberOfPeople = Util.AskForUInt("How many people are in your group?", _ui);

            uint[] ageOfPeople = new uint[NumberOfPeople];
            uint totalCost = 0;

            for (int i = 0; i < NumberOfPeople; i++)
            {
                ageOfPeople[i] = Util.AskForUInt($"What is the age of person {i + 1}?", _ui);

                if (ageOfPeople[i] < 20)
                {
                    totalCost += TicketPriceHelpers.Youth;
                }
                else if (ageOfPeople[i] > 64)
                {
                    totalCost += TicketPriceHelpers.Senior;
                }
                else
                {
                    totalCost += TicketPriceHelpers.Adult;
                }
            }

            _ui.Print($"Number of people: {NumberOfPeople}");
            _ui.Print($"Total cost: {totalCost} kr");
        }

        private void ShowMainMenu()
        {
            _ui.Print($"{Environment.NewLine}Welcome to LexNet Exercise 2!{Environment.NewLine}Please select an option from the menu below.{Environment.NewLine}" +
                $"{MenuHelpers.Exit}.Exit{Environment.NewLine}" +
                $"{MenuHelpers.TicketPrice}.Check ticket price{Environment.NewLine}" +
                $"{MenuHelpers.GroupPricing}.View group pricing{Environment.NewLine}" +
                $"{MenuHelpers.PrintInput10Times}.Print your input ten times{Environment.NewLine}" +
                $"{MenuHelpers.PrintThirdWord}.Split a sentence and display the third word");
        }
    }
}
