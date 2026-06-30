//Definindo o tipo de Registro
type Produto = {
    Id : int
    Nome : string
    Preco : decimal
}

//Criando uma instância do registro
//O F# infere automaticamente que este objeto é do tipo 'Produto' com base nos campos
let caneca = { Id = 1; Nome = "Caneca F#"; Preco = 45.00m }

//Acessando os campos
printfn "O produto %s custa R$ %.2f" caneca.Nome caneca.Preco
//Resultado no console: O produto Caneca F# custa R$ 45.00

//Atualização Imutável
let canecaComDesconto = { caneca with Preco = 35.00m }

printfn "Preço original: %.2f | Novo preço: %.2f" caneca.Preco canecaComDesconto.Preco
//Resultado no console: Preço original: 45.00 | Novo preço: 35.00