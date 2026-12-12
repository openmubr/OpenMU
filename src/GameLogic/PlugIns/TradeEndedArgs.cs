// <copyright file="TradeEndedArgs.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlugIns;

using MUnique.OpenMU.GameLogic.Views.Trade;

/// <summary>
/// The arguments of <see cref="ITradeEndedPlugIn"/>.
/// </summary>
/// <param name="Result">The result of the trade.</param>
/// <param name="Requester">The offer of the participant which requested the trade.</param>
/// <param name="Responder">The offer of the participant which got requested.</param>
public record TradeEndedArgs(TradeResult Result, TradeOffer Requester, TradeOffer Responder);

/// <summary>
/// What one participant had put into a trade when it ended.
/// </summary>
/// <param name="Trader">The participant. Its current <see cref="ITrader.Money"/> and inventory are those after the trade ended.</param>
/// <param name="Money">The zen which the participant offered. It was given to the partner only when the result is <see cref="TradeResult.Success"/>.</param>
/// <param name="Items">The items which the participant offered. They belong to the partner only when the result is <see cref="TradeResult.Success"/>.</param>
public record TradeOffer(ITrader Trader, int Money, IReadOnlyList<Item> Items);
