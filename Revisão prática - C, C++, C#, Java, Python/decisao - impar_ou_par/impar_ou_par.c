#include <stdio.h>
int main()
{
    int numero;
    printf("Digite um número: ");
    scanf("%d", &numero);
    
    if (numero % 2 == 0) {
      printf("%d é par.\n", numero);
    }
    
    else if (numero % 2 == 1) {
      printf("%d é ímpar.", numero);
    
    return 0;
    }
}