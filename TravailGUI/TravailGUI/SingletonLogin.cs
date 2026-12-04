using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Windows.Media.Protection.PlayReady;

namespace TravailGUI
{
    class SingletonLogin
    {
        static SingletonLogin instance = null;

        private SingletonLogin()
        {
            
        }

        public static SingletonLogin getInstance()
        {
            if (instance == null)
                instance = new SingletonLogin();

            return instance;
        }
    }

}
