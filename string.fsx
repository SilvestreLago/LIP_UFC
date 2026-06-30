//Strings Tradicionais e Escapes
let simples = "Olá, Mundo!\n"
printfn "String Tradicional:\n%s" simples

//Strings Verbatim
let caminho = @"C:\Users\Nome\Documentos"
printfn "String Verbatim:\n%s" caminho 
// Resultado: C:\Users\Nome\Documentos

//Interpolação de Strings
let nome = "F#"
let versao = 9
let mensagem = $"Linguagem: {nome}, Versão: {versao}"
printfn "Mensagem:\n%s" mensagem
// Resultado: Linguagem: F#, Versão: 9

// 4. Interpolação com Formatação de Tipos
let preco = 45.9876
let precoFormatado = sprintf "O valor é: R$ %.2f" preco
printfn "Preço Formatado:\n%s" precoFormatado
// Resultado: O valor é: R$ 45.99

//Manipulação Básica
let textoOriginal = "   funcional   "
let limpo = textoOriginal.Trim().ToUpper()
printfn "Texto Limpo:\n%s" limpo
// Resultado: "FUNCIONAL"

let primeiraLetra = limpo.[0]
printfn "Primeira Letra:\n%c" primeiraLetra
// Resultado: 'F' (do tipo 'char')