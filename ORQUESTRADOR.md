# Regras permanentes do orquestrador (2027-01-02)

A VM reinicia toda hora e mata orquestradores no meio. Sem isto fica impossivel fazer qualquer coisa:

1. Salvar progresso em disco com frequencia: ESTADO.md atualizado a cada passo, commits pequenos e frequentes, nada importante so em memoria ou log de processo.
2. Cada tarefa longa pode e deve criar seu proprio watchdog (cron) pra se vigiar/acordar se morrer, e deletar esse watchdog ao final da tarefa.
