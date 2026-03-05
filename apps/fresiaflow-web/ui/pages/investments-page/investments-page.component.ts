import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { TableModule } from 'primeng/table';
import { TagModule } from 'primeng/tag';
import { ProgressSpinnerModule } from 'primeng/progressspinner';
import { DialogModule } from 'primeng/dialog';
import { InputTextModule } from 'primeng/inputtext';
import { DropdownModule } from 'primeng/dropdown';
import { InputNumberModule } from 'primeng/inputnumber';
import { TooltipModule } from 'primeng/tooltip';
import { TabViewModule } from 'primeng/tabview';
import { InvestmentFacade } from '../../../application/investment.facade';
import { RiskLevel, RecommendationAction, MarketSentiment } from '../../../domain/investment.model';

@Component({
  selector: 'app-investments-page',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ButtonModule,
    CardModule,
    TableModule,
    TagModule,
    ProgressSpinnerModule,
    DialogModule,
    InputTextModule,
    DropdownModule,
    InputNumberModule,
    TooltipModule,
    TabViewModule
  ],
  templateUrl: './investments-page.component.html',
  styleUrls: ['./investments-page.component.css']
})
export class InvestmentsPageComponent implements OnInit {
  facade: InvestmentFacade;

  // Dialogs
  showCreatePortfolio = false;
  showAddPosition = false;
  showGenerateRec = false;
  showCreateWatchlist = false;

  // Forms
  newPortfolioName = '';
  newPortfolioRisk = RiskLevel.Medium;
  newPortfolioCapital = 10000;

  addSymbol = '';
  addQuantity = 0;
  addBuyPrice = 0;

  recSymbol = '';
  recRiskProfile = RiskLevel.Medium;

  newWatchlistName = '';

  riskOptions = [
    { label: 'Muy Bajo', value: RiskLevel.VeryLow },
    { label: 'Bajo', value: RiskLevel.Low },
    { label: 'Medio', value: RiskLevel.Medium },
    { label: 'Alto', value: RiskLevel.High },
    { label: 'Muy Alto', value: RiskLevel.VeryHigh }
  ];

  constructor(facade: InvestmentFacade) {
    this.facade = facade;
  }

  ngOnInit(): void {
    this.facade.loadAll();
  }

  async createPortfolio(): Promise<void> {
    await this.facade.createPortfolio(this.newPortfolioName, this.newPortfolioRisk, this.newPortfolioCapital);
    this.showCreatePortfolio = false;
    this.newPortfolioName = '';
  }

  async addPosition(): Promise<void> {
    const portfolio = this.facade.portfolio();
    if (!portfolio) return;
    await this.facade.addPosition(portfolio.id, this.addSymbol, this.addQuantity, this.addBuyPrice, new Date());
    this.showAddPosition = false;
    this.addSymbol = '';
    this.addQuantity = 0;
    this.addBuyPrice = 0;
  }

  async generateRecommendation(): Promise<void> {
    await this.facade.generateRecommendation(this.recSymbol, this.recRiskProfile);
    this.showGenerateRec = false;
    this.recSymbol = '';
  }

  async analyzePortfolio(): Promise<void> {
    const portfolio = this.facade.portfolio();
    if (!portfolio) return;
    await this.facade.analyzePortfolio(portfolio.id);
  }

  async createWatchlist(): Promise<void> {
    await this.facade.createWatchlist(this.newWatchlistName);
    this.showCreateWatchlist = false;
    this.newWatchlistName = '';
  }

  getActionSeverity(action: RecommendationAction): string {
    switch (action) {
      case RecommendationAction.StrongBuy: return 'success';
      case RecommendationAction.Buy: return 'success';
      case RecommendationAction.Hold: return 'warning';
      case RecommendationAction.Sell: return 'danger';
      case RecommendationAction.StrongSell: return 'danger';
      default: return 'info';
    }
  }

  getActionLabel(action: RecommendationAction): string {
    switch (action) {
      case RecommendationAction.StrongBuy: return 'Compra Fuerte';
      case RecommendationAction.Buy: return 'Comprar';
      case RecommendationAction.Hold: return 'Mantener';
      case RecommendationAction.Sell: return 'Vender';
      case RecommendationAction.StrongSell: return 'Venta Fuerte';
      default: return action;
    }
  }

  getSentimentIcon(sentiment: MarketSentiment): string {
    switch (sentiment) {
      case MarketSentiment.VeryBullish: return 'pi pi-angle-double-up';
      case MarketSentiment.Bullish: return 'pi pi-angle-up';
      case MarketSentiment.Neutral: return 'pi pi-minus';
      case MarketSentiment.Bearish: return 'pi pi-angle-down';
      case MarketSentiment.VeryBearish: return 'pi pi-angle-double-down';
      default: return 'pi pi-minus';
    }
  }

  getRiskLabel(risk: RiskLevel): string {
    switch (risk) {
      case RiskLevel.VeryLow: return 'Muy Bajo';
      case RiskLevel.Low: return 'Bajo';
      case RiskLevel.Medium: return 'Medio';
      case RiskLevel.High: return 'Alto';
      case RiskLevel.VeryHigh: return 'Muy Alto';
      default: return risk;
    }
  }
}
