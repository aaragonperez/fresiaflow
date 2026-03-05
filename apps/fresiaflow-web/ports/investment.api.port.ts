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

/**
 * Puerto (Port) para comunicación con la API de Inversiones.
 */
export interface InvestmentApiPort {
  getDashboard(): Promise<InvestmentDashboard>;
  getMarketOverview(): Promise<MarketOverview>;

  // Portfolio
  createPortfolio(name: string, riskProfile: RiskLevel, initialCapital: number, currency?: string): Promise<PortfolioSummary>;
  getPortfolio(id: string): Promise<PortfolioSummary>;
  addPosition(portfolioId: string, symbol: string, quantity: number, buyPrice: number, buyDate: Date): Promise<void>;
  closePosition(portfolioId: string, positionId: string, sellPrice: number): Promise<void>;
  updateRiskProfile(portfolioId: string, riskLevel: RiskLevel): Promise<void>;

  // Recomendaciones IA
  generateRecommendation(symbol: string, riskProfile: RiskLevel): Promise<Recommendation[]>;
  generateWatchlistRecommendations(watchlistId: string, riskProfile: RiskLevel): Promise<Recommendation[]>;
  analyzePortfolio(portfolioId: string): Promise<PortfolioAnalysis>;

  // Watchlists
  getWatchlists(): Promise<WatchlistSummary[]>;
  createWatchlist(name: string): Promise<WatchlistSummary>;
  addToWatchlist(watchlistId: string, symbol: string): Promise<void>;
  removeFromWatchlist(watchlistId: string, assetId: string): Promise<void>;
  deleteWatchlist(id: string): Promise<void>;

  // Búsqueda y datos de mercado
  searchAssets(query: string): Promise<AssetSearchResult[]>;
  getQuote(symbol: string): Promise<MarketQuote>;
  getNews(symbol?: string, limit?: number): Promise<MarketNewsItem[]>;
}
