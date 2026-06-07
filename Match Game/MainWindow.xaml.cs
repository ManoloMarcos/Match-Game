using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Match_Game
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            SetUpGame();
        }

        private void SetUpGame()
        {
            List<string> animalEmoji = new List<string>()
            {
                "🐈","🐈",
                "🐕","🐕",
                "🦘","🦘",
                "🐘","🐘",
                "🦔","🦔",
                "🦖","🦖",
                "🐀","🐀",
                "🐒","🐒",
            };

            Random random = new Random();

            // Usando o OfType para pegar APENAS os OBJETOS do tipo TextBlock que são filhos do MainGrid.
            // Foreach(Conteremos esse TIPO os FILHOS do PAI mainGrid que são do tipo TextBlock por X vezes)
            foreach (TextBlock textBlock in mainGrid.Children.OfType<TextBlock>())
            {
                // Temos 16 itens em a'nimalEmoji' -> De 0 à 15 será sorteado e Armazenado dentro do var 'index'. 
                int index = random.Next(animalEmoji.Count);
                // A var 'index' atribui um valor que corresponde ao indeice da Lista 'animalEmoji'. Esse emoji que será armazenado na var 'nextEmoji'
                string nextEmoji = animalEmoji[index];
                // O emoji será armazenado na própriedade text do controle textBlock
                textBlock.Text = nextEmoji;
                // Finaliza removendo o elemento do indice. 
                animalEmoji.RemoveAt(index);

                /*  Obs:    Foreach executa em ordem crescente (0 à 1,2,3,4...) de acordo com a quantidade de Elementos que ele encontrar.  
                            Se essas instruções executarem pela primeira vez, está determinando o Emoji para o primeiro textBlock. 
                            
                            animalEmoji.RemoveAt(index);   :    Sem isso, um valor sem uso continuará existindo na memória. Então temos que excluir  
                 */

            }

        }

        TextBlock lastTextBlockClicked;
        bool findingMatch = false;

        private void TextBlock_MouseDown(object sender, MouseButtonEventArgs e)
        {

            // 'as' para dizer ao C# que 'sender' é um objeto conhecido, esse objeto será identificado e alocado dentro da var 'textBlock' e 
            TextBlock textBlock = sender as TextBlock;
            
            // PRIMEIRA INTERAÇÃO: Se não houver nenhuma combinação. 
            if (findingMatch == false)
            {
                textBlock.Visibility = Visibility.Hidden;
                // Salvamos o objeto 'textBlock' do primeiro clique. Por ex. '🐀'e Todas suas propriedades.
                lastTextBlockClicked = textBlock;
                // Variável de controle
                findingMatch = true; 
            }
            // SEGUNDA INTERAÇÃO: Comparamos se propriedade text é o mesmo do objeto anteriormente clicado (lastTextBlockClicked).  
            else if (textBlock.Text == lastTextBlockClicked.Text)
            {
                textBlock.Visibility = Visibility.Hidden;
                findingMatch = false; 
            }
            else
            {
                lastTextBlockClicked.Visibility = Visibility.Visible;
                findingMatch = false;
            }
        }
    }
}
