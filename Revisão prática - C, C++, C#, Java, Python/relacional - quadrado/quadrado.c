#include <stdio.h>
int main()
{
    int numero, quadrado;
    printf("Digite um número inteiro: ");
    scanf("%d", &numero);
    
    quadrado = numero * numero;
    
    printf("\nO quadrado do seu número é %d", quadrado);
    
    return 0;
}