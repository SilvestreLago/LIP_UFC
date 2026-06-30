//Criando uma tupla (string * int * float)
let pessoa = ("Fulano", 28, 1.75)

//Acessando valores usando funções nativas (Apenas para tuplas de 2 elementos)
let par = (10, "Vinte")
let primeiro = fst par // Resultado: 10
let segundo = snd par  // Resultado: "Vinte"

//Desestruturando (A melhor forma de acessar qualquer tupla)
let (nome, idade, altura) = pessoa
printfn "Nome: %s, Idade: %d" nome idade
// Resultado no console: Nome: Fulano, Idade: 28