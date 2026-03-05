import { Injectable, signal, computed, Inject } from '@angular/core';
import {
  InvestmentDashboard,
  MarketOverview,
  PortfolioSummary,
  Recommendation,
  WatchlistSummary,
  PortfolioAnalysis,
  AssetSearchResult,
  MarketQuote,
  MarketNewsItem,
  RiskLevel
} from '../domain/investment.model';
import { InvestmentApiPort } from '../ports/investment.api.port';
import { INVESTMENT_API_PORT } from '../infrastructure/api/providers';

/**
 * Facade para gestión de Inversiones.
 * Gestiona el estado usando signals y proporciona métodos para cargar datos.
 */
@Injectable({ providedIn: 'root' })
export class InvestmentFacade {
  // Estado del dashboard
  private _dashboard = signal<InvestmentDashboard | null>(null);
  private _dashboardLoading = signal<boolean>(false);
  private _dashboardError = signal<string | null>(null);

  // Estado del mercado
  private _marketOverview = signal<MarketOverview | null>(null);
  private _marketLoading = signal<boolean>(false);

  // Estado de recomendaciones en generación
  private _generatingRecommendation = signal<boolean>(false);
  private _lastRecommendations = signal<Recommendation[]>([]);

  // Estado de análisis de portfolio
  private _portfolioAnalysis = signal<PortfolioAnalysis | null>(null);
  private _analyzingPortfolio = signal<boolean>(false);

  // Estado de búsqueda
  private _searchResults = signal<AssetSearchResult[]>([]);
  private _searching = signal<boolean>(false);

  // Estado de cotización seleccionada
  private _selectedQuote = signal<MarketQuote | null>(null);

  // Readonly signals
  readonly dashboard = this._dashboard.asReadonly();
  readonly dashboardLoading = this._dashboardLoading.asReadonly();
  readonly dashboardError = this._dashboardError.asReadonly();
  readonly marketOverview = this._marketOverview.asReadonly();
  readonly marketLoading = this._marketLoading.asReadonly();
  readonly generatingRecommendation = this._generatingRecommendation.asReadonly();
  readonly lastRecommendations = this._lastRecommendations.asReadonly();
  readonly portfolioAnalysis = this._portfolioAnalysis.asReadonly();
  readonly analyzingPortfolio = this._analyzingPortfolio.asReadonly();
  readonly searchResults = this._searchResults.asReadonly();
  readonly searching = this._searching.asReadonly();
  readonly selectedQuote = this._selectedQuote.asReadonly();

  // Computed signals
  readonly portfolio = computed(() => this._dashboard()?.portfolio ?? null);
  readonly activeRecommendations = computed(() => this._dashboard()?.activeRecommendations ?? []);
  readonly watchlists = computed(() => this._dashboard()?.watchlists ?? []);
  readonly hasPortfolio = computed(() => !!this._dashboard()?.portfolio);

  readonly topRecommendations = computed(() =>
    this.activeRecommendations()
      .sort((a, b) => b.confidenceScore - a.confidenceScore)
      .slice(0, 5)
  );

  constructor(@Inject(INVESTMENT_API_PORT) private investmentApi: InvestmentApiPort) {}

  async loadDashboard(): Promise<void> {
    this._dashboardLoading.set(true);
    this._dashboardError.set(null);
    try {
      const result = await this.investmentApi.getDashboard();
      this._dashboard.set(result);
    } catch (error: unknown) {
      this._dashboardError.set(error instanceof Error ? error.message : 'Error al cargar inversiones');
    } finally {
      this._dashboardLoading.set(false);
    }
  }

  async loadMarketOverview(): Promise<void> {
    this._marketLoading.set(true);
    try {
      const result = await this.investmentApi.getMarketOverview();
      this._marketOverview.set(result);
    } catch {
      // Silenciar errores de mercado
    } finally {
      this._marketLoading.set(false);
    }
  }

  async createPortfolio(name: string, riskProfile: RiskLevel, initialCapital: number): Promise<void> {
    await this.investmentApi.createPortfolio(name, riskProfile, initialCapital);
    await this.loadDashboard();
  }

  async addPosition(portfolioId: string, symbol: string, quantity: number, buyPrice: number, buyDate: Date): Promise<void> {
    await this.investmentApi.addPosition(portfolioId, symbol, quantity, buyPrice, buyDate);
    await this.loadDashboard();
  }

  async closePosition(portfolioId: string, positionId: string, sellPrice: number): Promise<void> {
    await this.investmentApi.closePosition(portfolioId, positionId, sellPrice);
    await this.loadDashboard();
  }

  async generateRecommendation(symbol: string, riskProfile: RiskLevel = RiskLevel.Medium): Promise<void> {
    this._generatingRecommendation.set(true);
    try {
      const result = await this.investmentApi.generateRecommendation(symbol, riskProfile);
      this._lastRecommendations.set(result);
      await this.loadDashboard();
    } finally {
      this._generatingRecommendation.set(false);
    }
  }

  async analyzePortfolio(portfolioId: string): Promise<void> {
    this._analyzingPortfolio.set(true);
    try {
      const result = await this.investmentApi.analyzePortfolio(portfolioId);
      this._portfolioAnalysis.set(result);
    } finally {
      this._analyzingPortfolio.set(false);
    }
  }

  async searchAssets(query: string): Promise<void> {
    if (!query || query.length < 2) {
      this._searchResults.set([]);
      return;
    }
    this._searching.set(true);
    try {
      const result = await this.investmentApi.searchAssets(query);
      this._searchResults.set(result);
    } finally {
      this._searching.set(false);
    }
  }

  async getQuote(symbol: string): Promise<void> {
    try {
      const result = await this.investmentApi.getQuote(symbol);
      this._selectedQuote.set(result);
    } catch {
      this._selectedQuote.set(null);
    }
  }

  async createWatchlist(name: string): Promise<void> {
    await this.investmentApi.createWatchlist(name);
    await this.loadDashboard();
  }

  async addToWatchlist(watchlistId: string, symbol: string): Promise<void> {
    await this.investmentApi.addToWatchlist(watchlistId, symbol);
    await this.loadDashboard();
  }

  async removeFromWatchlist(watchlistId: string, assetId: string): Promise<void> {
    await this.investmentApi.removeFromWatchlist(watchlistId, assetId);
    await this.loadDashboard();
  }

  async loadAll(): Promise<void> {
    await Promise.all([
      this.loadDashboard(),
      this.loadMarketOverview()
    ]);
  }
}
