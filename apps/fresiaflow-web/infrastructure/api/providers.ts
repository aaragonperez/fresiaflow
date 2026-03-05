import { Provider, InjectionToken } from '@angular/core';
import { TaskApiPort } from '../../ports/task.api.port';
import { InvoiceApiPort } from '../../ports/invoice.api.port';
import { DashboardApiPort } from '../../ports/dashboard.api.port';
import { InvestmentApiPort } from '../../ports/investment.api.port';
import { TaskHttpAdapter } from './task.http.adapter';
import { InvoiceHttpAdapter } from './invoice.http.adapter';
import { DashboardHttpAdapter } from './dashboard.http.adapter';
import { InvestmentHttpAdapter } from './investment.http.adapter';

/**
 * Tokens de inyección para los puertos.
 */
export const TASK_API_PORT = new InjectionToken<TaskApiPort>('TaskApiPort');
export const INVOICE_API_PORT = new InjectionToken<InvoiceApiPort>('InvoiceApiPort');
export const DASHBOARD_API_PORT = new InjectionToken<DashboardApiPort>('DashboardApiPort');
export const INVESTMENT_API_PORT = new InjectionToken<InvestmentApiPort>('InvestmentApiPort');

/**
 * Providers para inyección de dependencias en Angular.
 * Conecta puertos con sus adapters.
 */
export const FRESIAFLOW_PROVIDERS: Provider[] = [
  { provide: TASK_API_PORT, useClass: TaskHttpAdapter },
  { provide: INVOICE_API_PORT, useClass: InvoiceHttpAdapter },
  { provide: DASHBOARD_API_PORT, useClass: DashboardHttpAdapter },
  { provide: INVESTMENT_API_PORT, useClass: InvestmentHttpAdapter }
];

