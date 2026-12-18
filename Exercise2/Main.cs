using Exercise2.Abstractions;
using Exercise2.Helpers;
using System;
using System.Collections.Generic;
using System.IO.Pipes;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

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
                        PrintInput10Times();
                        break;
                    case MenuHelpers.PrintThirdWord:
                        SplitAndPrintTheThirdWord();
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
            var (Category, Price) = TicketPriceHelpers.GetTicketInfo(age);

            _ui.Print($"{Category} ticket price: {Price} kr");
        }

        private void GetGroupPricing()
        {
            uint NumberOfPeople = Util.AskForUInt("How many people are in your group?", _ui);

            uint[] ageOfPeople = new uint[NumberOfPeople];
            uint totalCost = 0;

            for (int i = 0; i < NumberOfPeople; i++)
            {
                ageOfPeople[i] = Util.AskForUInt($"What is the age of person {i + 1}?", _ui);
          
                totalCost += TicketPriceHelpers.GetTicketInfo(ageOfPeople[i]).Price;
            }

            _ui.Print($"Number of people: {NumberOfPeople}");
            _ui.Print($"Total cost: {totalCost} kr");
        }

        private void PrintInput10Times()
        {
            string input = string.Empty;
            bool continueInput = true;

            _ui.Print("Please enter your text (between 1 and 20 characters)");

            while (continueInput)
            {
                input = _ui.GetInput();

                if (input.Length < 1 || input.Length > 20)
                {
                    _ui.Print($"Invalid. Please enter your text again (between 1 and 20 characters)");
                }
                else
                {
                    continueInput = false;
                }
            }

            for (int i = 0; i < 10; i++)
            {
                _ui.Print($"{i + 1}. {input} ", newLine: false);
            }
        }

        private void SplitAndPrintTheThirdWord()
        { 
            var sentence = Util.AskForString("Please enter a sentence (minimum 3 words)", _ui);
            var words = sentence.Split(' ', StringSplitOptions.RemoveEmptyEntries); // RemoveEmptyEntries ignore empty strings

            if (words.Length >= 3)
            {
                _ui.Print($"The third word is: {words[2]}");
            }
            else
            {
                _ui.Print("The sentence does not contain at least three words.");
            }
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
