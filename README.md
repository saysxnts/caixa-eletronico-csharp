# Simulador de Caixa Eletrônico (ATM) em C#

![Status](https://img.shields.io/badge/status-conclu%C3%ADdo-brightgreen)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)

## 📖 Sobre o Projeto

Este é um projeto de aplicação de console desenvolvido em C# que simula as operações básicas de um caixa eletrônico (ATM). O principal objetivo é aplicar e demonstrar os conceitos fundamentais da **Programação Orientada a Objetos (OOP)**, como classes, objetos, encapsulamento e métodos.

A aplicação apresenta um menu interativo ao usuário, permitindo a realização de depósitos, saques e consultas de saldo em uma conta bancária fictícia.

---

## ✨ Funcionalidades

- **Verificação de Saldo:** Exibe o saldo atual da conta.
- **Realização de Depósitos:** Permite ao usuário adicionar fundos à conta.
- **Realização de Saques:** Permite ao usuário retirar fundos, com validação para não permitir saques com saldo insuficiente.
- **Menu Interativo:** Interface de linha de comando clara e fácil de usar.
- **Tratamento de Erros:** Valida as entradas do usuário para garantir que apenas valores numéricos válidos sejam processados.

---

## 🏛️ Arquitetura e Conceitos Praticados

Este projeto foi estruturado em torno dos pilares da Programação Orientada a Objetos e dos fundamentos da linguagem C#.

### **Programação Orientada a Objetos (OOP)**

- **Classes e Objetos:** A classe `ContaBancaria` foi criada como um "molde" para representar uma conta, e um objeto `minhaConta` é a instância concreta dessa classe com a qual interagimos.
- **Encapsulamento:** As propriedades (dados) como `Titular` e `Saldo` e os comportamentos (métodos) como `Depositar()` e `Sacar()` estão agrupados dentro da classe `ContaBancaria`.
- **Propriedades (Properties):** O uso de `get` e `private set` para a propriedade `Saldo` garante que ele só possa ser modificado de fora da classe através dos métodos públicos `Depositar()` e `Sacar()`, protegendo a integridade dos dados.
- **Construtores:** Um construtor é usado para inicializar um novo objeto `ContaBancaria` com valores iniciais para o titular e o saldo.

### **Linguagem C# e Ecossistema .NET**

- **Tipos de Dados Fortes:** Uso de tipos como `string` e `decimal` (ideal para valores monetários).
- **Estruturas de Controle:** Laço `while` para manter o menu ativo e estrutura `switch` para lidar com as escolhas do usuário.
- **Entrada e Saída de Console:** Interação com o usuário através de `Console.WriteLine()` e `Console.ReadLine()`.
- **Tratamento de Exceções:** Uso do bloco `try-catch` para lidar com `FormatException` caso o usuário digite um valor não numérico.
- **CLI do .NET:** O projeto foi criado e é executado usando a interface de linha de comando do .NET (`dotnet new console`, `dotnet run`).

---

## 🚀 Como Rodar o Projeto

### **Pré-requisitos**

- É necessário ter o **.NET SDK** instalado (versão 6.0 ou superior). Você pode baixá-lo no [site oficial da Microsoft](https://dotnet.microsoft.com/download).

### **Execução**

1.  **Clone o repositório**:
    ```bash
    git clone [https://github.com/seu-usuario/seu-repositorio.git](https://github.com/seu-usuario/seu-repositorio.git)
    ```

2.  **Navegue até a pasta do projeto**:
    ```bash
    cd SimuladorCaixaEletronico
    ```

3.  **Execute a aplicação**:
    ```bash
    dotnet run
    ```
4.  O menu do caixa eletrônico aparecerá no seu terminal. Siga as instruções na tela para interagir com a sua conta.

---

## ✒️ Autor

**Guilherme**
