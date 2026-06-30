//Criando um Set
let conjuntoA = Set [ 1; 2; 3; 3; 4 ]
// Resultado: Conjunto com [1; 2; 3; 4]
printfn "Conjunto A:\n%A" conjuntoA

let conjuntoB = Set [ 3; 4; 5; 6 ]
printfn "Conjunto B:\n%A" conjuntoB

//Operações Matemáticas de Conjunto
let uniao = Set.union conjuntoA conjuntoB
printfn "União:\n%A" uniao
// Resultado: Conjunto com [1; 2; 3; 4; 5; 6]

let intersecao = Set.intersect conjuntoA conjuntoB
printfn "Interseção:\n%A" intersecao
// Resultado: Conjunto com [3; 4]

let diferenca = Set.difference conjuntoA conjuntoB
printfn "Diferença:\n%A" diferenca
// Resultado: Conjunto com [1; 2]

//Verificar se um elemento existe
let existeNumeroTris = conjuntoA.Contains 3
printfn "Existe o número 3 no conjunto A? %b" existeNumeroTris
// Resultado: true