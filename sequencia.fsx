//Criando uma sequência simples
let deUmADez = seq { 1 .. 10 }
// Resultado: seq [1; 2; 3; 4; ...]

//Sequência com passos
let impares = seq { 1 .. 2 .. 10 }
// Resultado: seq [1; 3; 5; 7; 9]

//Sequência Infinita
let rec numerosNaturais desde = 
    seq {
        yield desde
        yield! numerosNaturais (desde + 1) // Chama recursivamente sob demanda
    }

let infinitos = numerosNaturais 1
// Se você tentar imprimir 'infinitos' direto, o programa não trava. 
// Ele só vai calcular os números que você pedir.

//Pegando apenas os 5 primeiros elementos da sequência infinita
let primeirosCinco = infinitos |> Seq.take 5
printfn "%A" primeirosCinco
// Resultado no console: seq [1; 2; 3; 4; 5]