import { HubConnectionBuilder, LogLevel } from '@microsoft/signalr';

const CLIENT_START_TIME = String(Date.now());

function getClientId() {
  const key = 'cms_browser_client_id';
  let id = sessionStorage.getItem(key);
  if (!id) {
    id = `browser_${Math.random().toString(36).slice(2, 10)}`;
    sessionStorage.setItem(key, id);
  }
  return id;
}

/**
 * Connect to CMS.Plugin.RuntimeVariable VariablesHub (/hubs/v1/variables).
 * Receives "variablesChange" dictionaries and invokes onVariablesChange(map).
 */
export function createVariablesHubConnection({ onVariablesChange, onStateChange } = {}) {
  const clientId = getClientId();
  const url = `/hubs/v1/variables?clientId=${encodeURIComponent(clientId)}&clientStartTime=${encodeURIComponent(CLIENT_START_TIME)}`;

  const connection = new HubConnectionBuilder()
    .withUrl(url)
    .withAutomaticReconnect([0, 2000, 5000, 10000])
    .configureLogging(LogLevel.Warning)
    .build();

  connection.on('variablesChange', (payload) => {
    if (payload && typeof payload === 'object' && onVariablesChange) {
      onVariablesChange(payload);
    }
  });

  connection.onreconnecting(() => onStateChange?.('reconnecting'));
  connection.onreconnected(() => onStateChange?.('connected'));
  connection.onclose(() => onStateChange?.('disconnected'));

  return {
    connection,
    async start() {
      await connection.start();
      onStateChange?.('connected');
    },
    async stop() {
      onStateChange?.('disconnected');
      await connection.stop();
    },
  };
}

/**
 * Connect to CMS.Plugin.DataEvent DataEventHub (/hubs/v1/dataevent).
 * Supports subscribing to alarm state callbacks via BeginAlarmsEvent / StopAlarmsEvent.
 */
export function createDataEventHubConnection({ onStateChange } = {}) {
  const connection = new HubConnectionBuilder()
    .withUrl('/hubs/v1/dataevent')
    .withAutomaticReconnect([0, 2000, 5000, 10000])
    .configureLogging(LogLevel.Warning)
    .build();

  connection.onreconnecting(() => onStateChange?.('reconnecting'));
  connection.onreconnected(() => onStateChange?.('connected'));
  connection.onclose(() => onStateChange?.('disconnected'));

  return {
    connection,
    async start() {
      await connection.start();
      onStateChange?.('connected');
    },
    async subscribeAlarms({ alarmPointIDs, state = 1, all = false, callbackId, onEvent }) {
      if (!alarmPointIDs?.length || !callbackId) return;
      connection.off(callbackId);
      connection.on(callbackId, (data) => onEvent?.(data));
      await connection.invoke('BeginAlarmsEvent', { alarmPointIDs, state, all }, callbackId);
    },
    async unsubscribeAlarms(callbackId) {
      if (!callbackId) return;
      connection.off(callbackId);
      try {
        await connection.invoke('StopAlarmsEvent', callbackId);
      } catch {
        // ignore when disconnected
      }
    },
    async stop() {
      onStateChange?.('disconnected');
      await connection.stop();
    },
  };
}
