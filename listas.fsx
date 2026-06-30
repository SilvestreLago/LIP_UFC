//Criando uma lista
let numeros = [ 1; 2; 3; 4; 5 ]

//Adicionando um elemento no TOPO
let novosNumeros = 0 :: numeros // Resultado: [0; 1; 2; 3; 4; 5]

//Concatenando duas listas
let listaMaisLonga = numeros @ [ 6; 7; 8 ]

//Pattern Matching
match numeros with
| [] -> printfn "A lista está vazia."
| cabeca :: cauda -> printfn "Primeiro elemento: %d, Resto da lista: %A" cabeca cauda
// Saída: Primeiro elemento: 1, Resto da lista: [2; 3; 4; 5]