using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Animation;

namespace CarLuxGalera
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();

            // Focar no campo de usuário ao iniciar
            Loaded += (s, e) => {
                txtUsername.Focus();
            };
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Password;

            // Credenciais pré-definidas
            if (username == "administrador" && password == "admin123")
            {
                // Animação de sucesso
                AnimateLoginSuccess();

                // ⚠️ REMOVA O MessageBox E DESCOMENTE ESTAS LINHAS ⚠️
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
            }
            else
            {
                // Animação de erro
                AnimateLoginError();
                MessageBox.Show("Usuário ou senha incorretos!\n\nDica: Use 'administrador' e 'admin123'",
                              "Erro de Login", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void AnimateLoginSuccess()
        {
            var animation = new DoubleAnimation(1.0, 1.1, TimeSpan.FromSeconds(0.1));
            animation.AutoReverse = true;
            btnLogin.BeginAnimation(OpacityProperty, animation);
        }

        private void AnimateLoginError()
        {
            var animation = new DoubleAnimation(0.9, 1.0, TimeSpan.FromSeconds(0.1));
            animation.AutoReverse = true;
            animation.RepeatBehavior = new RepeatBehavior(3);
            btnLogin.BeginAnimation(OpacityProperty, animation);
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        // Permitir arrastar a janela
        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            this.DragMove();
        }
    }
}