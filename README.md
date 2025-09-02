# 🖥️ HelpDesk Utils

Um aplicativo desktop em **C# (WinForms)** que reúne comandos úteis do **CMD** e **PowerShell** para profissionais de HelpDesk.  
O objetivo é facilitar o dia a dia de suporte técnico, oferecendo uma interface amigável para executar rapidamente diagnósticos e automações comuns no Windows.

---

## 📌 Funcionalidades

✅ Executar comandos do **CMD** (ex: `ipconfig`, `ping`, `tracert`, `netstat`)  
✅ Executar comandos do **PowerShell** (ex: `Get-Process`, `Get-Service`, `Get-ComputerInfo`)  
✅ Saída dos comandos exibida em uma janela própria estilo terminal  
✅ Botões organizados por categorias (Rede, Sistema, Processos, Serviços, Usuários)  
✅ Possibilidade de copiar os resultados para enviar em chamados  
✅ Estrutura extensível: adicione novos botões e comandos facilmente  

---

## 🛠️ Tecnologias Utilizadas

- [C#](https://learn.microsoft.com/pt-br/dotnet/csharp/)  
- [WinForms](https://learn.microsoft.com/pt-br/dotnet/desktop/winforms/)  
- [System.Diagnostics.Process](https://learn.microsoft.com/pt-br/dotnet/api/system.diagnostics.process)  
- [System.Management.Automation](https://learn.microsoft.com/pt-br/dotnet/api/system.management.automation) (para comandos PowerShell nativos)  

---

## 🚀 Como Usar

1. Clone o repositório:
   ```bash
   git clone https://github.com/seu-usuario/helpdesk-utils.git
