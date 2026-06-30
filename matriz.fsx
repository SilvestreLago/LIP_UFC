//Criando uma matriz 2D
let matriz = 
    array2D [
        [ 1; 2; 3 ]
        [ 4; 5; 6 ]
        [ 7; 8; 9 ]
    ]

//Acessando um elemento [linha, coluna]
let elemento = matriz.[1, 2] 
printfn "Elemento na linha 1, coluna 2: %d" elemento 
//Resultado no console: Elemento na linha 1, coluna 2: 6

//Modificando um elemento (Mutabilidade)
matriz.[0, 0] <- 10 

//Exibindo a matriz modificada
printfn "Matriz modificada:\n%A" matriz
// [[10; 2; 3]
//  [4; 5; 6]
//  [7; 8; 9]]