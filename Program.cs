using System;
using BancoApp;
class cajeroAutomatico
{

    static void Main()
    {
        Cuenta user = new Cuenta(12345, 6161, 1000);

        while (user.usingSystem)
        {

            user.LogIn();

            if (user.usingSystem == false)
            {
                break;
            }

            while (user.usingMenu)
            {
                user.MenuPrincipal();

                user.SelectOption();
            }
        }
    }
}