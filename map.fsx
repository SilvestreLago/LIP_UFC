//Criando um Map a partir de uma lista de tuplas
let capitais = 
    Map [
        ("Brasil", "Brasília")
        ("Portugal", "Lisboa")
        ("Angola", "Luanda")
    ]

//Procurando um valor pela chave (Retorna um Option: Some ou None)
let capitalPt = capitais.TryFind "Portugal"
// Resultado: Some "Lisboa"

let capitalInexistente = capitais.TryFind "França"
// Resultado: None

//Adicionando/Atualizando elementos
let capitaisExpandido = capitais.Add("Moçambique", "Maputo")
// 'capitais' continua igual; 'capitaisExpandido' tem 4 elementos.

//Operações com o módulo Map
let capitaisEmMaiusculo =
    capitais
    |> Map.map (fun chave valor -> valor.ToUpper())

// Resultado no console: 
printfn "Capitais:\n%A" capitaisEmMaiusculo
// Map [("Angola", "LUANDA"); ("Brasil", "BRASÍLIA"); ("Portugal", "LISBOA")]