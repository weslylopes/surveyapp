import { CommonModule } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { DatePickerModule } from 'primeng/datepicker';
import { DropdownModule } from 'primeng/dropdown';
import { InputTextModule } from 'primeng/inputtext';
import { MessageModule } from 'primeng/message';
import { TableModule } from 'primeng/table';
import { TagModule } from 'primeng/tag';
import { AuthService } from '../../core/auth/auth.service';
import { SorteiosService, ParticipanteSorteioDto, SorteioDto } from '../../core/management/sorteios.service';

@Component({
  selector: 'app-sorteios-participantes-page',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    RouterLink,
    CardModule,
    ButtonModule,
    InputTextModule,
    DatePickerModule,
    DropdownModule,
    TableModule,
    TagModule,
    MessageModule
  ],
  templateUrl: './sorteios-participantes.page.html',
  styleUrl: './sorteios-participantes.page.scss'
})
export class SorteiosParticipantesPage {
  private readonly sorteiosService = inject(SorteiosService);
  private readonly authService = inject(AuthService);

  protected readonly loading = signal(false);
  protected readonly mensagemErro = signal<string | null>(null);
  protected readonly participantes = signal<ParticipanteSorteioDto[]>([]);
  protected readonly sorteios = signal<SorteioDto[]>([]);
  protected readonly sorteioOptions = signal<{ label: string; value: number | null }[]>([]);
  protected readonly filialId = signal<number | null>(this.authService.session()?.idFilial ?? null);
  protected readonly clienteId = signal<number | null>(this.authService.session()?.idCliente ?? null);
  protected readonly role = this.authService.role;

  protected readonly filtroIdSorteio = signal<number | null>(null);
  protected readonly filtroDataInicio = signal<Date | null>(null);
  protected readonly filtroDataFim = signal<Date | null>(null);

  constructor() {
    this.carregarSorteiosParaFiltro();
    this.pesquisar();
  }

  protected carregarSorteiosParaFiltro(): void {
    const idFilial = this.filialId();
    if (!idFilial) return;

    this.sorteiosService.listarPorFilial(idFilial).subscribe({
      next: (itens) => {
        const opcoes = itens.map((s) => ({ label: s.titulo ?? `Sorteio ${s.idSorteio}`, value: s.idSorteio }));
        this.sorteioOptions.set([{ label: 'Todos os sorteios', value: null }, ...opcoes]);
        this.sorteios.set(itens);
      },
      error: () => this.sorteioOptions.set([{ label: 'Erro ao carregar sorteios', value: null }])
    });
  }

  protected pesquisar(): void {
    const role = this.role();
    const idFilial = this.filialId();
    const idCliente = this.clienteId();

    if (!idFilial && !idCliente) {
      this.mensagemErro.set('Contexto de sessão inválido.');
      return;
    }

    const params = {
      idSorteio: this.filtroIdSorteio() ?? undefined,
      dataInicio: this.filtroDataInicio()?.toISOString() ?? undefined,
      dataFim: this.filtroDataFim()?.toISOString() ?? undefined
    };

    this.loading.set(true);
    this.mensagemErro.set(null);

    const req$ = role === 'MATRIZ' && idCliente
      ? this.sorteiosService.listarParticipantesPorCliente(idCliente, params)
      : this.sorteiosService.listarParticipantesPorFilial(idFilial!, params);

    req$.pipe(finalize(() => this.loading.set(false))).subscribe({
      next: (itens) => this.participantes.set(itens),
      error: (e: unknown) => {
        console.error('Failed to load participantes:', e);
        this.mensagemErro.set('Não foi possível carregar os participantes.');
      }
    });
  }

  protected limparFiltros(): void {
    this.filtroIdSorteio.set(null);
    this.filtroDataInicio.set(null);
    this.filtroDataFim.set(null);
    this.pesquisar();
  }

  protected isMATRIZ(): boolean {
    return this.role() === 'MATRIZ' || this.role() === 'DEVELOPER';
  }
}
