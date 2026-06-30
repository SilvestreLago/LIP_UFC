//Definindo a União Discriminada
type FormaPagamento =
    | Dinheiro
    | CartaoCredito of numeroCartao: string * bandeira: string
    | Pix of chavePix: string

//Criando instâncias de cada caso
let pagamento1 = Dinheiro
let pagamento2 = CartaoCredito ("1234-5678-9012", "Visa")
let pagamento3 = Pix "teste@email.com"

//Processando a DU usando Pattern Matching
//O compilador do F# OBRIGA a tratar todos os casos.
let processarPagamento pagamento =
    match pagamento with
    | Dinheiro -> 
        "Recebido em dinheiro."
    
    | CartaoCredito (numero, bandeira) -> 
        sprintf "Cartão %s (Final %s) aprovado." bandeira (numero.Substring(8))
    
    | Pix chave -> 
        sprintf "Pix enviado para a chave: %s" chave

// Executando as funções
printfn "%s" (processarPagamento pagamento3)
// Resultado no console: Pix enviado para a chave: teste@email.com