/**
 * Modelos de dominio para el módulo de Inversiones.
 */

export enum AssetType {
  Stock = 'Stock',
  ETF = 'ETF',
  MutualFund = 'MutualFund',
  Bond = 'Bond',
  Crypto = 'Crypto',
  Commodity = 'Commodity',
  RealEstate = 'RealEstate',
  Index = 'Index'
}

export enum RiskLevel {
  VeryLow = 'VeryLow',
  Low = 'Low',
  Medium = 'Medium',
  High = 'High',
  VeryHigh = 'VeryHigh'
}

export enum RecommendationAction {
  StrongBuy = 'StrongBuy',
  Buy = 'Buy',
  Hold = 'Hold',
  Sell = 'Sell',
  StrongSell = 'StrongSell'
}

export enum MarketSentiment {
  VeryBearish = 'VeryBearish',
  Bearish = 'Bearish',
  Neutral = 'Neutral',
  Bullish = 'Bullish',
  VeryBullish = 'VeryBullish'
}

export interface PortfolioSummary {
  id: string;
  name: string;
  totalInvested: number;
  currentValue: number;
  totalReturn: number;
  totalReturnPercent: number;
  riskProfile: RiskLevel;
  positions: PositionSummary[];
}

export interface PositionSummary {
  positionId: string;
  symbol: string;
  name: string;
  assetType: AssetType;
  quantity: number;
  buyPrice: number;
  currentPrice: number;
  returnPercent: number;
  allocationPercent: number;
}

export interface Recommendation {
  id: string;
  symbol: string;
  assetName: string;
  assetType: AssetType;
  action: RecommendationAction;
  risk: RiskLevel;
  confidenceScore: number;
  currentPrice: number;
  targetPrice?: number;
  stopLoss?: number;
  rationale: string;
  technicalAnalysis?: string;
  fundamentalAnalysis?: string;
  sentiment: MarketSentiment;
  timeHorizon: string;
  expectedReturn?: number;
  generatedAt: Date;
}

export interface WatchlistSummary {
  id: string;
  name: string;
  itemCount: number;
  items: WatchlistItem[];
}

export interface WatchlistItem {
  id: string;
  symbol: string;
  name: string;
  currentPrice: number;
  changePercent: number;
  alertPriceAbove?: number;
  alertPriceBelow?: number;
}

export interface MarketIndex {
  symbol: string;
  name: string;
  price: number;
  change: number;
  changePercent: number;
}

export interface MarketNewsItem {
  title: string;
  summary: string;
  source: string;
  url: string;
  publishedAt: Date;
  sentiment: string;
}

export interface MarketOverview {
  indices: MarketIndex[];
  latestNews: MarketNewsItem[];
}

export interface InvestmentDashboard {
  portfolio?: PortfolioSummary;
  activeRecommendations: Recommendation[];
  watchlists: WatchlistSummary[];
  dailySummary?: MarketDailySummary;
}

export interface MarketDailySummary {
  marketOverview: string;
  overallSentiment: string;
  topOpportunities: string[];
  topRisks: string[];
  keyEvents: string[];
  recommendation: string;
  generatedAt: Date;
}

export interface PortfolioAnalysis {
  totalValue: number;
  totalReturn: number;
  totalReturnPercent: number;
  riskAssessment: string;
  diversificationScore: string;
  suggestedActions: RebalanceAction[];
  summary: string;
}

export interface RebalanceAction {
  symbol: string;
  action: string;
  suggestedAllocation?: number;
  reason: string;
}

export interface AssetSearchResult {
  symbol: string;
  name: string;
  type: string;
  exchange: string;
  currency: string;
}

export interface MarketQuote {
  symbol: string;
  name: string;
  price: number;
  change: number;
  changePercent: number;
  volume: number;
  marketCap?: number;
  peRatio?: number;
  dividendYield?: number;
  high52Week: number;
  low52Week: number;
  timestamp: Date;
}
