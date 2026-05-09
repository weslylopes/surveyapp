import { Component, inject } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { CardModule } from 'primeng/card';

@Component({
  selector: 'app-module-home-page',
  standalone: true,
  imports: [CardModule],
  templateUrl: './module-home.page.html',
  styleUrl: './module-home.page.scss'
})
export class ModuleHomePage {
  private readonly route = inject(ActivatedRoute);
  protected readonly moduleTitle = this.route.snapshot.data['title'] ?? 'Modulo';
}
