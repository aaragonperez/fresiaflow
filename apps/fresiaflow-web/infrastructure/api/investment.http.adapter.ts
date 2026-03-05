import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { InvestmentApiPort } from '../../ports/investment.api.port';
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
} from '../../domain/investment.model';
import { firstValueFrom } from 'rxjs';

/**
 * Adapter HTTP para el puerto de Inversiones.
 */
@Injectable({ providedIn: 'root' })
export class InvestmentHttpAdapter implements InvestmentApiPort {
  private readonly baseUrl = '/api/investments';

  constructor(private http: HttpClient) {}

  async getDashboard(): Promise<InvestmentDashboard> {
    return await firstValueFrom(
      this.http.get<InvestmentDashboard>(`${this.baseUrl}/dashboard`)
    );
  }

  async getMarketOverview(): Promise<MarketOverview> {
    return await firstValueFrom(
      this.http.get<MarketOverview>(`${this.baseUrl}/market-overview`)
    );
  }

  async createPortfolio(name: string, riskProfile: RiskLevel, initialCapital: number, currency = 'EUR'): Promise<PortfolioSummary> {
    return await firstValueFrom(
      this.http.post<PortfolioSummary>(`${this.baseUrl}/portfolios`, {
        name, riskProfile, initialCapital, currency
      })
    );
  }

  async getPortfolio(id: string): Promise<PortfolioSummary> {
    return await firstValueFrom(
      this.http.get<PortfolioSummary>(`${this.baseUrl}/portfolios/${id}`)
    );
  }

  async addPosition(portfolioId: string, symbol: string, quantity: number, buyPrice: number, buyDate: Date): Promise<void> {
    await firstValueFrom(
      this.http.post(`${this.baseUrl}/portfolios/${portfolioId}/positions`, {
        symbol, quantity, buyPrice, buyDate: buyDate.toISOString()
      })
    );
  }

  async closePosition(portfolioId: string, positionId: string, sellPrice: number): Promise<void> {
    await firstValueFrom(
      this.http.post(`${this.baseUrl}/portfolios/${portfolioId}/positions/${positionId}/close`, { sellPrice })
    );
  }

  async updateRiskProfile(portfolioId: string, riskLevel: RiskLevel): Promise<void> {
    await firstValueFrom(
      this.http.patch(`${this.baseUrl}/portfolios/${portfolioId}/risk-profile`, { riskLevel })
    );
  }

  async generateRecommendation(symbol: string, riskProfile: RiskLevel): Promise<Recommendation[]> {
    return await firstValueFrom(
      this.http.post<Recommendation[]>(`${this.baseUrl}/recommendations/asset`, { symbol, riskProfile })
    );
  }

  async generateWatchlistRecommendations(watchlistId: string, riskProfile: RiskLevel): Promise<Recommendation[]> {
    return await firstValueFrom(
      this.http.post<Recommendation[]>(`${this.baseUrl}/recommendations/watchlist/${watchlistId}`, { riskProfile })
    );
  }

  async analyzePortfolio(portfolioId: string): Promise<PortfolioAnalysis> {
    return await firstValueFrom(
      this.http.post<PortfolioAnalysis>(`${this.baseUrl}/portfolios/${portfolioId}/analyze`, {})
    );
  }

  async getWatchlists(): Promise<WatchlistSummary[]> {
    return await firstValueFrom(
      this.http.get<WatchlistSummary[]>(`${this.baseUrl}/watchlists`)
    );
  }

  async createWatchlist(name: string): Promise<WatchlistSummary> {
    return await firstValueFrom(
      this.http.post<WatchlistSummary>(`${this.baseUrl}/watchlists`, { name })
    );
  }

  async addToWatchlist(watchlistId: string, symbol: string): Promise<void> {
    await firstValueFrom(
      this.http.post(`${this.baseUrl}/watchlists/${watchlistId}/assets`, { symbol })
    );
  }

  async removeFromWatchlist(watchlistId: string, assetId: string): Promise<void> {
    await firstValueFrom(
      this.http.delete(`${this.baseUrl}/watchlists/${watchlistId}/assets/${assetId}`)
    );
  }

  async deleteWatchlist(id: string): Promise<void> {
    await firstValueFrom(
      this.http.delete(`${this.baseUrl}/watchlists/${id}`)
    );
  }

  async searchAssets(query: string): Promise<AssetSearchResult[]> {
    return await firstValueFrom(
      this.http.get<AssetSearchResult[]>(`${this.baseUrl}/assets/search`, { params: { query } })
    );
  }

  async getQuote(symbol: string): Promise<MarketQuote> {
    return await firstValueFrom(
      this.http.get<MarketQuote>(`${this.baseUrl}/assets/${symbol}/quote`)
    );
  }

  async getNews(symbol?: string, limit = 20): Promise<MarketNewsItem[]> {
    const params: any = { limit: limit.toString() };
    if (symbol) params.symbol = symbol;
    return await firstValueFrom(
      this.http.get<MarketNewsItem[]>(`${this.baseUrl}/news`, { params })
    );
  }
}
