import { Component, OnInit } from '@angular/core';

/**
 * Página de inversiones en la app móvil.
 * Muestra un resumen del portfolio, recomendaciones IA y cotizaciones.
 */
@Component({
  selector: 'app-investments-page',
  standalone: true,
  templateUrl: './investments-page.component.html',
  styleUrls: ['./investments-page.component.css']
})
export class InvestmentsPageComponent implements OnInit {
  portfolio: any = null;
  recommendations: any[] = [];
  loading = false;

  ngOnInit(): void {
    // TODO: Conectar con InvestmentFacade cuando esté disponible
  }
}
