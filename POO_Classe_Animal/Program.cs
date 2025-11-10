using System;

namespace SistemaAnimal
{
    class Animal
    {
        private string nome;
        private float peso;
        private int idade;

        // Construtor para inicializar os valores
        public Animal(string nome, float peso, int idade)
        {
            this.nome = nome;
            this.peso = peso;
            this.idade = idade;
        }

        // Setters
        public void SetNome(string nome)
        {
            this.nome = nome;
        }
        public void SetPeso(float peso)
        {
            this.peso = peso;
        }
        public void SetIdade(int idade)
        {
            this.idade = idade;
        }
        // Getters
        public string GetNome()
        {
            return nome;
        }
        public float GetPeso()
        {
            return peso;
        }
        public int GetIdade()
        {
            return idade;
        }
    }

    class Cachorro : Animal
    {
        private string raca;
        private float altura;
        // construtor que chama o construtor da classe Animal
        public Cachorro(string nome, float peso, int idade, string raca, float altura)
            : base(nome, peso, idade)
        {
            this.raca = raca;
            this.altura = altura;
        }
        // Setters
        public void SetRaca(string raca)
        {
            this.raca = raca;
        }
        public void SetAltura(float altura)
        {
            this.altura = altura;
        }
        // Getters
        public string GetRaca()
        {
            return raca;
        }
        public float GetAltura()
        {
            return altura;
        }
    }

    class Gato : Animal
    {
        private string cor;
        private string tipoPelo;
        // construtor que chama o construtor da classe Animal
        public Gato(string nome, float peso, int idade, string cor)
            : base(nome, peso, idade)
        {
            this.cor = cor;
        }
        // Set
        public void SetCor(string cor)
        {
            this.cor = cor;
        }
        // Get
        public string GetCor()
        {
            return cor;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sistema de Cadastro de Animais:");
            // Entrada de Dados
            Console.WriteLine("Digite o nome do animal:");
            string nomeAnimal = Console.ReadLine();

            Console.WriteLine("Digite o peso do animal:");
            float pesoAnimal = float.Parse(Console.ReadLine());

            Console.WriteLine("Digite a idade do animal:");
            int idadeAnimal = int.Parse(Console.ReadLine());

            // criando objeto tipo Animal
            Animal animal = new Animal(nomeAnimal, pesoAnimal, idadeAnimal);

            //Mostrando os dados do animal
            Console.WriteLine($"nome: {animal.GetNome()}");
            Console.WriteLine($"peso: {animal.GetPeso()}");
            Console.WriteLine($"idade: {animal.GetIdade()}");

            //Você pode adicionar mais funcionalidades conforme necessário
        }
    }
}