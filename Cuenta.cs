using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BancoApp
{
    public class Cuenta
    {
        public int cuenta;
        public int pin;
        public decimal saldo;
        public bool usingSystem;
        public bool usingMenu;
        public int intentosPin;

        public Cuenta(int cuenta, int pin, decimal saldo)
        {
            this.cuenta = cuenta;
            this.pin = pin;
            this.saldo = saldo;
            this.usingSystem = true;
            this.usingMenu = true;
            this.intentosPin = 0;
        }

        public void ConsultarSaldo()
        {
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine($"Su saldo actual es de: ${this.saldo}");
            Console.WriteLine();
            Console.WriteLine();
        }

        public void Deposit()
        {
            Console.WriteLine();
            Console.WriteLine();
            Console.Write("Ingrese la cantidad a depositar: ");
            int amount = Convert.ToInt32(Console.ReadLine());

            if (amount <= 0)
            {
                Console.WriteLine("No puedes depositar menor a 0");
            }
            else
            {
                this.saldo += amount;
                Console.WriteLine("Depósito exitoso!");
                Console.WriteLine($"Su nuevo saldo es de: ${this.saldo}");
            }


        }
        public void WithDraw()
        {
            Console.WriteLine();
            Console.WriteLine();
            Console.Write("Ingrese la cantidad a retirar: ");
            int amount = Convert.ToInt32(Console.ReadLine());

            if (this.saldo - amount < 0)
            {
                Console.WriteLine("No tienes saldo suficiente!");
                Console.WriteLine($"Usted esta tratando de retirar {amount} y su cuenta solo tiene {this.saldo}!");

            }
            else
            {
                this.saldo -= amount;
                Console.WriteLine("retiro exitoso!");
                Console.WriteLine($"Su nuevo saldo es de: ${this.saldo}");
            }
        }

        public void ChangePin()
        {
            Console.WriteLine();
            Console.WriteLine();
            Console.Write("Ingrese su nuevo PIN de 4 digitos: ");
            String newPin = Console.ReadLine();

            if (newPin.Length != 4)
            {
                Console.WriteLine("Por favor, entre un codigo de 4 digitos!");
            }
            else
            {
                this.pin = Convert.ToInt32(newPin);
                Console.WriteLine("Su PIN ha sido cambiado correctamente.");
            }

        }

        public void LogIn()
        {
            Console.WriteLine("Bienvenido al Cajero automatico");

            bool numValid = true;
            while (numValid)
            {
                Console.Write("Ingrese su numero de cuenta: ");
                int userNumber = Convert.ToInt32(Console.ReadLine());

                if (userNumber == this.cuenta)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Ingrese un numero de cuenta valido!");
                    Console.WriteLine();
                }
            }

            bool pinValid = true;
            while (pinValid)
            {
                if (this.intentosPin == 3)
                {
                    Console.WriteLine("Usted ha alcanzado el numero maximo de intentos.");
                    Console.WriteLine("Vuelva mas tarde.");
                    this.usingSystem = false;
                    pinValid = false;
                    break;
                }
                Console.Write("Ingrese su PIN: ");
                int userPin = Convert.ToInt32(Console.ReadLine());

                if (userPin == this.pin)
                {
                    break;
                }
                else
                {
                    this.intentosPin++;
                    Console.WriteLine("Ingrese un pin valido!");
                    Console.WriteLine();
                }
            }
        }
        public void MenuPrincipal()
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine("Menú Principal:");
            Console.WriteLine("1. Consultar saldo");
            Console.WriteLine("2. Depositar dinero");
            Console.WriteLine("3. Retirar dinero");
            Console.WriteLine("4. Cambiar PIN");
            Console.WriteLine("5. Salir");
            Console.WriteLine();
        }

        public void SelectOption()
        {
            Console.Write("Seleccione una opcion: ");
            int userChoice = Convert.ToInt32(Console.ReadLine());

            switch (userChoice)
            {
                case 1:
                    ConsultarSaldo();
                    break;
                case 2:
                    Deposit();
                    break;
                case 3:
                    WithDraw();
                    break;
                case 4:
                    ChangePin();
                    break;
                case 5:
                    //Salir del programa
                    this.usingSystem = false;
                    this.usingMenu = false;

                    //despedida
                    Console.WriteLine("---------------------------------------------");
                    Console.WriteLine("-Muchas Gracias por usar nuestros servicios!-");
                    Console.WriteLine("---------------------------------------------");
                    break;

            }
        }
    }
}
