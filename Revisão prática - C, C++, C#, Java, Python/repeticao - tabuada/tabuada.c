#include <stdio.h>
int main()
{
  int numero;
  printf("Digite um número inteiro: \n");
  scanf("%d", &numero);
  
  for (int i=1; i<=10; i++){
  printf("%0.0d\n", numero * i);
  }
}